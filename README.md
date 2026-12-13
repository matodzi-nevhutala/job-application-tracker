# Job Application Tracker

![CI](https://github.com/matodzi-nevhutala/job-application-tracker/actions/workflows/ci.yml/badge.svg)

A full-stack web app for tracking job applications. Save the jobs you are applying for, move them through a pipeline (Wishlist, Applied, Interview, Offer, Rejected), and let an AI analysis compare your CV with each job advert: a match score, skill gaps, tailored CV bullet points backed by evidence from your real CV, a cover letter draft and likely interview questions.

Built with **ASP.NET Core 10**, **React + TypeScript** and **SQL Server**. It runs locally (see [Getting started](#getting-started)); it is not hosted online.

## Screenshots

| Applications (list and details) | AI analysis |
|---|---|
| ![Applications page](docs/screenshots/applications.png) | ![AI analysis](docs/screenshots/analysis.png) |

| Board | Insights |
|---|---|
| ![Board](docs/screenshots/board.png) | ![Insights](docs/screenshots/insights.png) |

## How it works

This is a personal job-hunting notebook. It does not find jobs for you: you find them on sites like Indeed, LinkedIn or company career pages, then track them here.

1. **Save your CV** once on the My CV page.
2. **Add a job** you found: title, company, link and the pasted job advert. It starts in the Wishlist.
3. **Analyse it.** The AI compares your CV with the advert: match score, matched and missing skills, tailored CV bullets (each checked against your real CV), a cover letter draft and interview questions.
4. **Apply on the real site**, then move the job to Applied. Keep moving it through Interview, Offer or Rejected.
5. **Check Insights** for how many applications you sent, how many got a reply and how many reached an interview.

AI analysis currently runs in **demo mode**: a keyword matcher, clearly labelled in the app. The app depends on an `IAiService` interface, so a real AI provider can be connected without changing the rest of the code.

## Features

- **Accounts:** register and log in, with passwords hashed using BCrypt and sessions handled with JWT tokens. An expired session sends you back to the login page.
- **Private data:** every user only ever sees their own applications and CV
- **Applications page:** a job-site style layout with a search bar, status filters with counts, a sortable list (most recent or best match) and a details pane
- **Board:** drag and drop cards between the five status columns
- **My CV:** save a master CV once, used by the AI analysis
- **AI analysis per job:** match score, matched and missing skills, tailored CV bullets, cover letter draft, interview questions. Results are saved, so reopening a job costs nothing, and the score shows as a badge in the list.
- **Insights dashboard:** jobs tracked, applications sent, response rate, interview rate, applications per week
- **Rate limiting:** a per-user hourly cap on AI analyses (configurable)

## Tech stack

| Part | Technology |
|---|---|
| Frontend | React, TypeScript, Vite, React Router |
| Backend | ASP.NET Core 10 Web API (controllers), Entity Framework Core |
| Database | SQL Server |
| Auth | JWT bearer tokens, BCrypt password hashing |
| Testing | xUnit (unit tests and in-memory database tests) |
| CI | GitHub Actions (build and test on every push) |

## Architecture

```mermaid
flowchart LR
    Browser["React + TypeScript app"] -->|"JSON over HTTPS + JWT"| API["ASP.NET Core Web API"]
    API --> DB[("SQL Server via EF Core")]
    API --> AI{{"IAiService"}}
    AI --> Fake["FakeAiService (demo mode, no key needed)"]
    AI -.-> Real["Real AI provider (planned)"]
```

The API follows a simple layered design: **controllers** handle HTTP, **services** hold the logic and talk to the database, and **DTOs** define exactly what goes in and out of the API.

### Data model

```mermaid
erDiagram
    USER ||--o{ JOB_APPLICATION : owns
    JOB_APPLICATION ||--o| APPLICATION_ANALYSIS : has
    USER {
        int Id
        string FullName
        string Email
        string PasswordHash
        string MasterCvText
    }
    JOB_APPLICATION {
        int Id
        int UserId
        string CompanyName
        string JobTitle
        string Status
        string JobDescription
        datetime DateApplied
    }
    APPLICATION_ANALYSIS {
        int Id
        int JobApplicationId
        int MatchScore
        string ResultJson
        string Provider
    }
```

## Design decisions worth noting

- **Data isolation.** Every query is filtered by the logged-in user's id, which comes from the signed token and never from the request body. Asking for someone else's application looks identical to asking for one that does not exist (404). Automated tests cover this.
- **Never trust AI output.** The AI must name the line of the user's real CV that each suggested bullet is based on. The API then checks that the line really exists in the CV and sets `evidenceVerified` itself, so the AI cannot vouch for its own answer. Scores are clamped to 0 to 100 and lists are cleaned and capped.
- **Swappable AI.** The app depends on an `IAiService` interface. A built-in `FakeAiService` powers demo mode with no key and no cost, and a real provider can be plugged in by changing one line in `Program.cs`. The UI clearly labels demo results.
- **Cost control.** AI endpoints are rate limited per user (`RateLimits:AiPerHour` in settings), and token counts are stored with each analysis.
- **Secrets stay out of the repository.** The JWT signing key lives in .NET user-secrets, not in source control.
- **Responsive feel.** Moving a card updates the screen immediately and rolls back if the API rejects the change.
- **One shared data hook.** The Applications, Board and Insights pages all use a single `useApplications` hook, so loading and editing logic is written once.

## Project structure

```
JobTracker/            ASP.NET Core API: Controllers, Services, Dtos, Models, Data, Migrations
JobTracker.Tests/      xUnit tests
frontend/              React + TypeScript app (src/pages, components, hooks, api, auth)
.github/workflows/     GitHub Actions CI pipeline
docs/screenshots/      Images used in this README
deploy-prepare.ps1     Builds the React app and publishes the API with it included
```

## Getting started

**Prerequisites:** [.NET 10 SDK](https://dotnet.microsoft.com/download), [Node.js 22+](https://nodejs.org), and SQL Server (LocalDB comes with Visual Studio).

```bash
# 1. Clone
git clone https://github.com/matodzi-nevhutala/job-application-tracker.git
cd job-application-tracker

# 2. Backend: set the JWT signing key (any random text of 32+ characters)
cd JobTracker
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "REPLACE-WITH-A-LONG-RANDOM-SECRET-OF-AT-LEAST-32-CHARACTERS"

# 3. Create the database (needs: dotnet tool install --global dotnet-ef)
dotnet ef database update

# 4. Run the API (https://localhost:7176)
dotnet run --launch-profile https
```

In a second terminal:

```bash
# 5. Frontend
cd frontend
npm install
npm run dev        # http://localhost:5173
```

The frontend finds the API through `frontend/.env.development` (`VITE_API_URL=https://localhost:7176`). Adjust the port there if yours differs. Then open http://localhost:5173, create an account, and save a CV on the **My CV** page before using the AI analysis.

**Run the tests** (from the repository root):

```bash
dotnet test
```

## API overview

| Method | Route | Purpose |
|---|---|---|
| POST | `/api/Auth/register` | Create an account and receive a token |
| POST | `/api/Auth/login` | Log in and receive a token |
| GET / PUT | `/api/Profile/cv` | Read or save the master CV |
| GET / POST | `/api/Applications` | List (with `status` and `search` filters) or create |
| GET / PUT / DELETE | `/api/Applications/{id}` | Read, edit or delete one application |
| PATCH | `/api/Applications/{id}/status` | Move to another status |
| GET / POST | `/api/applications/{id}/analysis` | Read the saved analysis, or run a new one (rate limited) |

Interactive API docs are available at `/scalar` when running in development.

## Known limitations

- AI analysis is a **demo keyword matcher**, not a language model
- Jobs are added by hand: there is no job feed or import from job sites yet
- The login token is kept in the browser's local storage. Production apps often prefer secure cookies, and there are no refresh tokens or email verification yet
- Not hosted online

## Roadmap

- Connect a real AI provider behind `IAiService`
- Import a job from a pasted link
- Upload a PDF CV and extract its text
- Email reminders for applications with no update after 7 days
- Process long AI requests in a background service
- Docker Compose setup and a hosted demo

## Author

Matodzi Nevhutala, software development student. [GitHub](https://github.com/matodzi-nevhutala)
