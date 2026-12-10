// THE APPLICATIONS PAGE: the home page, laid out like a job site.
// A search bar and filters on top, a list of jobs on the left, and the selected job's details on the right.
import { useState } from 'react';
import { useApplications } from '../hooks/useApplications';
import ApplicationDetail from '../components/ApplicationDetail';
import ApplicationForm from '../components/ApplicationForm';
import { STATUSES } from '../types';
import type { ApplicationInput, ApplicationStatus, JobApplication } from '../types';
import { scoreClass } from '../utils/score';

// What the pop-up form is doing right now: closed (null), adding, or editing one.
type FormState =
  | { mode: 'create'; status: ApplicationStatus }
  | { mode: 'edit'; application: JobApplication }
  | null;

type SortMode = 'recent' | 'match';

// The filter chips: "All" plus the five statuses.
const FILTERS: Array<'All' | ApplicationStatus> = ['All', ...STATUSES];

export default function ApplicationsPage() {
  const { applications, loading, error, setError, create, update, move, remove, setMatchScore } =
    useApplications();

  const [search, setSearch] = useState('');
  const [statusFilter, setStatusFilter] = useState<'All' | ApplicationStatus>('All');
  const [sort, setSort] = useState<SortMode>('recent');
  const [selectedId, setSelectedId] = useState<number | null>(null);
  const [form, setForm] = useState<FormState>(null);

  // FILTER: keep only the jobs that match the search text AND the chosen status.
  const term = search.trim().toLowerCase();
  const filtered = applications.filter((a) => {
    const matchesStatus = statusFilter === 'All' || a.status === statusFilter;
    const matchesSearch =
      term === '' || [a.jobTitle, a.companyName, a.location ?? ''].some((text) => text.toLowerCase().includes(term));
    return matchesStatus && matchesSearch;
  });

  // SORT: "recent" keeps the order the API gave us (most recently changed first).
  // "match" puts the highest AI match score first; jobs with no score go last.
  const sorted =
    sort === 'match' ? [...filtered].sort((a, b) => (b.matchScore ?? -1) - (a.matchScore ?? -1)) : filtered;

  // The job shown on the right: the one you clicked, or the first in the list if none is chosen yet.
  const selected = sorted.find((a) => a.id === selectedId) ?? sorted[0] ?? null;

  // ADD or EDIT (called by the form)
  async function handleSave(input: ApplicationInput) {
    if (form?.mode === 'edit') {
      await update(form.application.id, input);
    } else {
      const created = await create(input);
      // Clear the filters so the new job is visible, and select it.
      setSearch('');
      setStatusFilter('All');
      setSelectedId(created.id);
    }
    setForm(null); // close the pop-up
  }

  // DELETE (after asking "are you sure?")
  async function handleDelete(application: JobApplication) {
    const sure = window.confirm(`Delete "${application.jobTitle}" at ${application.companyName}?`);
    if (!sure) return;

    try {
      await remove(application);
      setSelectedId(null);
    } catch {
      setError('Could not delete that application. Please try again.');
    }
  }

  return (
    <div className="page">
      {/* The big search bar at the top, like a job site. */}
      <section className="search-band">
        <div className="search-bar">
          <input
            type="search"
            placeholder="Search your applications by job title, company or location"
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            aria-label="Search your applications"
          />
          <button type="button" className="primary" onClick={() => setForm({ mode: 'create', status: 'Wishlist' })}>
            + Add job
          </button>
        </div>
      </section>

      {/* Filter chips with a count on each. */}
      <div className="filter-row">
        {FILTERS.map((filter) => {
          const count =
            filter === 'All' ? applications.length : applications.filter((a) => a.status === filter).length;

          return (
            <button
              key={filter}
              type="button"
              className={`filter-chip ${statusFilter === filter ? 'active' : ''}`}
              onClick={() => setStatusFilter(filter)}
            >
              {filter} ({count})
            </button>
          );
        })}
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
      ) : applications.length === 0 ? (
        <div className="empty-state">
          <h2>No applications yet</h2>
          <p className="muted">Add the first job you want to track.</p>
          <button type="button" className="primary" onClick={() => setForm({ mode: 'create', status: 'Wishlist' })}>
            + Add job
          </button>
        </div>
      ) : (
        <div className="split">
          {/* LEFT: the list of jobs */}
          <div className="job-list">
            <div className="list-header">
              <h2 className="list-heading">
                Your applications <span className="muted">({sorted.length})</span>
              </h2>
              <select value={sort} onChange={(e) => setSort(e.target.value as SortMode)} aria-label="Sort applications">
                <option value="recent">Most recent</option>
                <option value="match">Best match</option>
              </select>
            </div>

            {sorted.length === 0 ? (
              <p className="muted">No applications match your search.</p>
            ) : (
              sorted.map((application) => (
                <button
                  key={application.id}
                  type="button"
                  className={`job-item ${selected?.id === application.id ? 'selected' : ''}`}
                  onClick={() => setSelectedId(application.id)}
                >
                  <span className="job-item-tags">
                    <span className={`badge badge-${application.status}`}>{application.status}</span>
                    {/* The AI match score, only shown once the job has been analysed. */}
                    {application.matchScore !== null && (
                      <span className={`match ${scoreClass(application.matchScore)}`}>
                        {application.matchScore}% match
                      </span>
                    )}
                  </span>
                  <span className="job-item-title">{application.jobTitle}</span>
                  <span className="job-item-company">{application.companyName}</span>
                  {application.location && <span className="job-item-meta">{application.location}</span>}
                  {application.salaryRange && <span className="pill">{application.salaryRange}</span>}
                </button>
              ))
            )}
          </div>

          {/* RIGHT: the details of the selected job */}
          {selected ? (
            <ApplicationDetail
              application={selected}
              onEdit={(a) => setForm({ mode: 'edit', application: a })}
              onDelete={handleDelete}
              onStatusChange={move}
              onAnalysed={(score) => setMatchScore(selected.id, score)}
            />
          ) : (
            <div className="detail">
              <p className="muted">Select an application to see its details.</p>
            </div>
          )}
        </div>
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