// THE JOB BOARD: five columns, cards you can drag between them,
// and a form to add or edit applications. All data comes from our C# API.
import { useEffect, useState } from 'react';
import type { DragEvent } from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '../auth/useAuth';
import { ApiError } from '../api/client';
import {
  createApplication,
  deleteApplication,
  getApplications,
  updateApplication,
  updateStatus,
} from '../api/applications';
import ApplicationCard from '../components/ApplicationCard';
import ApplicationForm from '../components/ApplicationForm';
import { STATUSES } from '../types';
import type { ApplicationInput, ApplicationStatus, JobApplication } from '../types';

// What the pop-up form is doing right now: closed (null), adding, or editing one.
type FormState =
  | { mode: 'create'; status: ApplicationStatus }
  | { mode: 'edit'; application: JobApplication }
  | null;

export default function BoardPage() {
  const { user, logout } = useAuth();

  // STATE: everything this page needs to remember.
  const [applications, setApplications] = useState<JobApplication[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [form, setForm] = useState<FormState>(null);
  const [dragOver, setDragOver] = useState<ApplicationStatus | null>(null); // column being hovered

  // LOAD the applications once, when the page first appears.
  useEffect(() => {
    getApplications()
      .then(setApplications)
      .catch((err) => {
        if (err instanceof ApiError && err.status === 401) {
          logout(); // the token expired or is invalid, so go back to the login page
        } else {
          setError('Could not load your applications. Is the API running?');
        }
      })
      .finally(() => setLoading(false));
  }, [logout]);

  // ADD or EDIT (called by the form)
  async function handleSave(input: ApplicationInput) {
    if (form?.mode === 'edit') {
      const id = form.application.id;
      await updateApplication(id, input);
      // Update our local copy so the screen changes instantly.
      setApplications((prev) =>
        prev.map((a) => (a.id === id ? { ...a, ...input, updatedAt: new Date().toISOString() } : a)),
      );
    } else {
      const created = await createApplication(input);
      setApplications((prev) => [created, ...prev]);
    }
    setForm(null); // close the pop-up
  }

  // MOVE a card to another column.
  // "Optimistic update": we move it on screen FIRST so it feels instant,
  // then tell the API. If the API says no, we put it back.
  async function handleMove(application: JobApplication, status: ApplicationStatus) {
    if (application.status === status) return;

    const before = applications;
    setApplications((prev) => prev.map((a) => (a.id === application.id ? { ...a, status } : a)));

    try {
      await updateStatus(application.id, status);
    } catch {
      setApplications(before);
      setError('Could not move that card. Please try again.');
    }
  }

  // DELETE (after asking "are you sure?")
  async function handleDelete(application: JobApplication) {
    const sure = window.confirm(`Delete "${application.jobTitle}" at ${application.companyName}?`);
    if (!sure) return;

    try {
      await deleteApplication(application.id);
      setApplications((prev) => prev.filter((a) => a.id !== application.id));
    } catch {
      setError('Could not delete that application. Please try again.');
    }
  }

  // DRAG AND DROP, step 2: a card was dropped on a column. Read back the id we hid in the drag.
  function handleDrop(event: DragEvent<HTMLElement>, status: ApplicationStatus) {
    event.preventDefault();
    setDragOver(null);
    const id = Number(event.dataTransfer.getData('text/plain'));
    const application = applications.find((a) => a.id === id);
    if (application) {
      void handleMove(application, status);
    }
  }

  return (
    <div className="page">
      <header className="topbar">
        <h1>Job Tracker</h1>
        <div className="topbar-right">
          <button type="button" className="primary" onClick={() => setForm({ mode: 'create', status: 'Wishlist' })}>
            + Add job
          </button>
          <Link to="/cv" className="nav-link">
            My CV
          </Link>
          <span>{user?.fullName}</span>
          <button type="button" onClick={logout}>
            Log out
          </button>
        </div>
      </header>

      {error && (
        <div className="error banner" role="alert">
          {error}
          <button type="button" className="link" onClick={() => setError(null)}>
            Dismiss
          </button>
        </div>
      )}

      {loading ? (
        <p className="muted board-message">Loading your applications...</p>
      ) : (
        <main className="board">
          {/* One column per status. map() repeats this block 5 times. */}
          {STATUSES.map((status) => {
            const items = applications.filter((a) => a.status === status);

            return (
              <section
                key={status}
                className={`column column-${status} ${dragOver === status ? 'drag-over' : ''}`}
                // Without preventDefault in onDragOver, the browser refuses to allow a drop.
                onDragOver={(e) => {
                  e.preventDefault();
                  setDragOver(status);
                }}
                onDragLeave={(e) => {
                  // Only clear when the pointer really leaves the column (not just moves onto a card).
                  if (!e.currentTarget.contains(e.relatedTarget as Node | null)) {
                    setDragOver(null);
                  }
                }}
                onDrop={(e) => handleDrop(e, status)}
              >
                <header className="column-header">
                  <h2>{status}</h2>
                  <span className="count">{items.length}</span>
                </header>

                <div className="column-body">
                  {items.map((application) => (
                    <ApplicationCard
                      key={application.id}
                      application={application}
                      onEdit={(a) => setForm({ mode: 'edit', application: a })}
                      onDelete={handleDelete}
                      onStatusChange={handleMove}
                    />
                  ))}
                  {items.length === 0 && <p className="empty">Nothing here yet</p>}
                </div>

                <button type="button" className="add" onClick={() => setForm({ mode: 'create', status })}>
                  + Add
                </button>
              </section>
            );
          })}
        </main>
      )}

      {/* The pop-up form. "key" makes React build a fresh form each time it opens. */}
      {form && (
        <ApplicationForm
          key={form.mode === 'edit' ? form.application.id : `new-${form.status}`}
          initial={form.mode === 'edit' ? form.application : null}
          defaultStatus={form.mode === 'create' ? form.status : form.application.status}
          onSave={handleSave}
          onCancel={() => setForm(null)}
        />
      )}
    </div>
  );
}