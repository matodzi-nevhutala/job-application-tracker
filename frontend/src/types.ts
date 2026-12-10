// TYPES
// TypeScript lets us describe the SHAPE of the data coming from our API.
// These match the C# DTOs exactly. If we make a typo later, for example
// "application.compnyName", the editor underlines it in red straight away.

// ---------- Login ----------

// What the API sends back after a successful register or login.
export interface AuthResponse {
  token: string;
  expiresAt: string; // dates arrive as text (ISO format)
  fullName: string;
  email: string;
}

// The little bit about the logged-in person that we keep in the browser.
export interface User {
  fullName: string;
  email: string;
}

// ---------- Job applications ----------

// The five board columns, in order. "as const" makes TypeScript treat this as an
// exact list of words (not just "some strings"). It matches the C# ApplicationStatus enum.
export const STATUSES = ['Wishlist', 'Applied', 'Interview', 'Offer', 'Rejected'] as const;

// A type made from that list: only one of those 5 words is allowed.
export type ApplicationStatus = (typeof STATUSES)[number];

// One job application, exactly as the API returns it (ApplicationResponse.cs).
export interface JobApplication {
  id: number;
  companyName: string;
  jobTitle: string;
  jobUrl: string | null; // "string | null" = text, or empty
  location: string | null;
  salaryRange: string | null;
  jobDescription: string | null;
  notes: string | null;
  status: ApplicationStatus;
  dateApplied: string | null;
  createdAt: string;
  updatedAt: string;
  matchScore: number | null; // the AI match score, or null if the job hasn't been analysed yet
}

// What we SEND when creating or editing (CreateApplicationRequest.cs / UpdateApplicationRequest.cs).
// No id and no timestamps: the server decides those.
export interface ApplicationInput {
  companyName: string;
  jobTitle: string;
  jobUrl: string | null;
  location: string | null;
  salaryRange: string | null;
  jobDescription: string | null;
  notes: string | null;
  status: ApplicationStatus;
  dateApplied: string | null;
}