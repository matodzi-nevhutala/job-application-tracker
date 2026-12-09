// ONE CARD on the board = one job application.
import type { DragEvent } from 'react';
import { STATUSES } from '../types';
import type { ApplicationStatus, JobApplication } from '../types';

// "Props" are the values a parent passes INTO a component, like function arguments.
interface Props {
  application: JobApplication;
  onEdit: (application: JobApplication) => void;
  onDelete: (application: JobApplication) => void;
  onStatusChange: (application: JobApplication, status: ApplicationStatus) => void;
  onAnalyse: (application: JobApplication) => void; // opens the AI analysis panel
}

export default function ApplicationCard({
  application,
  onEdit,
  onDelete,
  onStatusChange,
  onAnalyse,
}: Props) {
  // DRAG AND DROP, step 1: when you start dragging a card, hide its id inside the drag.
  // The column you drop it on will read this id back out.
  function handleDragStart(event: DragEvent<HTMLElement>) {
    event.dataTransfer.setData('text/plain', String(application.id));
    event.dataTransfer.effectAllowed = 'move';
  }

  return (
    <article className="card" draggable onDragStart={handleDragStart}>
      <h3>{application.jobTitle}</h3>
      <p className="card-company">{application.companyName}</p>

      {/* "x && <p>..." shows the paragraph only when x has a value. */}
      {application.location && <p className="card-meta">{application.location}</p>}
      {application.salaryRange && <p className="card-meta">{application.salaryRange}</p>}
      {application.jobUrl && (
        <a className="card-link" href={application.jobUrl} target="_blank" rel="noreferrer">
          View job ad
        </a>
      )}

      <div className="card-actions">
        {/* A dropdown that moves the card too (handy on phones, where dragging is awkward). */}
        <select
          value={application.status}
          onChange={(e) => onStatusChange(application, e.target.value as ApplicationStatus)}
          aria-label="Move to column"
        >
          {STATUSES.map((status) => (
            <option key={status} value={status}>
              {status}
            </option>
          ))}
        </select>
        <button type="button" className="ai" onClick={() => onAnalyse(application)}>
          AI analysis
        </button>
        <button type="button" onClick={() => onEdit(application)}>
          Edit
        </button>
        <button type="button" className="danger" onClick={() => onDelete(application)}>
          Delete
        </button>
      </div>
    </article>
  );
}