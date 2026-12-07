// THE ADD / EDIT FORM, shown as a pop-up window (a "modal").
import { useState } from 'react';
import type { FormEvent } from 'react';
import { ApiError } from '../api/client';
import { STATUSES } from '../types';
import type { ApplicationInput, ApplicationStatus, JobApplication } from '../types';

interface Props {
  initial: JobApplication | null; // null = adding a new one, otherwise we are editing this one
  defaultStatus: ApplicationStatus; // the column to start in when adding
  onSave: (input: ApplicationInput) => Promise<void>;
  onCancel: () => void;
}

// The API rejects empty text for optional links, so we turn "" into null before sending.
const emptyToNull = (value: string) => (value.trim() === '' ? null : value.trim());

export default function ApplicationForm({ initial, defaultStatus, onSave, onCancel }: Props) {
  // One piece of state per input box. When editing, they start with the saved values.
  // "??" means "use the value on the left, unless it is null/undefined, then use the right".
  const [companyName, setCompanyName] = useState(initial?.companyName ?? '');
  const [jobTitle, setJobTitle] = useState(initial?.jobTitle ?? '');
  const [location, setLocation] = useState(initial?.location ?? '');
  const [salaryRange, setSalaryRange] = useState(initial?.salaryRange ?? '');
  const [jobUrl, setJobUrl] = useState(initial?.jobUrl ?? '');
  const [status, setStatus] = useState<ApplicationStatus>(initial?.status ?? defaultStatus);
  // A date input wants "2026-12-08", so we cut the time off the saved value.
  const [dateApplied, setDateApplied] = useState(initial?.dateApplied?.slice(0, 10) ?? '');
  const [jobDescription, setJobDescription] = useState(initial?.jobDescription ?? '');
  const [notes, setNotes] = useState(initial?.notes ?? '');

  const [error, setError] = useState<string | null>(null);
  const [saving, setSaving] = useState(false);

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setError(null);
    setSaving(true);

    try {
      await onSave({
        companyName: companyName.trim(),
        jobTitle: jobTitle.trim(),
        jobUrl: emptyToNull(jobUrl),
        location: emptyToNull(location),
        salaryRange: emptyToNull(salaryRange),
        jobDescription: emptyToNull(jobDescription),
        notes: emptyToNull(notes),
        status,
        dateApplied: dateApplied ? `${dateApplied}T00:00:00Z` : null,
      });
      // On success the parent closes this window, so there is nothing more to do here.
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Could not save. Is the API running?');
      setSaving(false);
    }
  }

  return (
    <div className="modal-backdrop">
      <form className="modal" onSubmit={handleSubmit}>
        <h2>{initial ? 'Edit application' : 'Add application'}</h2>

        <div className="form-grid">
          <label className="field">
            Job title *
            <input value={jobTitle} onChange={(e) => setJobTitle(e.target.value)} required maxLength={150} />
          </label>

          <label className="field">
            Company *
            <input value={companyName} onChange={(e) => setCompanyName(e.target.value)} required maxLength={150} />
          </label>

          <label className="field">
            Location
            <input value={location} onChange={(e) => setLocation(e.target.value)} maxLength={150} />
          </label>

          <label className="field">
            Salary range
            <input value={salaryRange} onChange={(e) => setSalaryRange(e.target.value)} maxLength={100} />
          </label>

          <label className="field">
            Link to the job ad
            <input
              type="url"
              placeholder="https://..."
              value={jobUrl}
              onChange={(e) => setJobUrl(e.target.value)}
              maxLength={500}
            />
          </label>

          <label className="field">
            Column
            <select value={status} onChange={(e) => setStatus(e.target.value as ApplicationStatus)}>
              {STATUSES.map((s) => (
                <option key={s} value={s}>
                  {s}
                </option>
              ))}
            </select>
          </label>

          <label className="field">
            Date applied
            <input type="date" value={dateApplied} onChange={(e) => setDateApplied(e.target.value)} />
          </label>
        </div>

        <label className="field">
          Job description
          <textarea
            rows={5}
            placeholder="Paste the job advert here. The AI feature will read this later."
            value={jobDescription}
            onChange={(e) => setJobDescription(e.target.value)}
          />
        </label>

        <label className="field">
          Notes
          <textarea rows={3} value={notes} onChange={(e) => setNotes(e.target.value)} />
        </label>

        {error && (
          <div className="error" role="alert">
            {error}
          </div>
        )}

        <div className="modal-actions">
          <button type="button" onClick={onCancel} disabled={saving}>
            Cancel
          </button>
          <button type="submit" className="primary" disabled={saving}>
            {saving ? 'Saving...' : 'Save'}
          </button>
        </div>
      </form>
    </div>
  );
}