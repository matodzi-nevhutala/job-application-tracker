// THE BOARD PAGE: five columns, cards you can drag between them,
// a form to add or edit applications, and the AI analysis pop-up.
// (Loading and changing the data now lives in the useApplications hook.)
import { useState } from 'react';
import type { DragEvent } from 'react';
import { useApplications } from '../hooks/useApplications';
import AnalysisPanel from '../components/AnalysisPanel';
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
  const { applications, loading, error, setError, create, update, move, remove } = useApplications();

  const [form, setForm] = useState<FormState>(null);
  const [analysing, setAnalysing] = useState<JobApplication | null>(null); // job shown in the AI pop-up
  const [dragOver, setDragOver] = useState<ApplicationStatus | null>(null); // column being hovered

  // ADD or EDIT (called by the form)
  async function handleSave(input: ApplicationInput) {
    if (form?.mode === 'edit') {
      await update(form.application.id, input);
    } else {
      await create(input);
    }
    setForm(null); // close the pop-up
  }

  // DELETE (after asking "are you sure?")
  async function handleDelete(application: JobApplication) {
    const sure = window.confirm(`Delete "${application.jobTitle}" at ${application.companyName}?`);
    if (!sure) return;

    try {
      await remove(application);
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
      void move(application, status);
    }
  }

  return (
    <div className="page">
      <div className="page-toolbar">
        <h1>Board</h1>
        <button type="button" className="primary" onClick={() => setForm({ mode: 'create', status: 'Wishlist' })}>
          + Add job
        </button>
      </div>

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
                      onStatusChange={move}
                      onAnalyse={setAnalysing}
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

      {/* The AI analysis pop-up for the chosen job. */}
      {analysing && <AnalysisPanel key={analysing.id} application={analysing} onClose={() => setAnalysing(null)} />}
    </div>
  );
}