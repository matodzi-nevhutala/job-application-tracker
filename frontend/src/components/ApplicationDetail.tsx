// THE DETAILS PANE (right side of the Applications page): everything about ONE job.
import { STATUSES } from '../types';
import type { ApplicationStatus, JobApplication } from '../types';
import AnalysisView from './AnalysisView';

interface Props {
  application: JobApplication;
  onEdit: (application: JobApplication) => void;
  onDelete: (application: JobApplication) => void;
  onStatusChange: (application: JobApplication, status: ApplicationStatus) => void;
  onAnalysed: (score: number) => void; // lets the list show the new match score
}

export default function ApplicationDetail({ application, onEdit, onDelete, onStatusChange, onAnalysed }: Props) {
  return (
    <section className="detail">
      <div>
        <h2>{application.jobTitle}</h2>
        <p className="detail-company">
          {application.companyName}
          {application.location ? ` · ${application.location}` : ''}
        </p>
      </div>

      <div className="detail-actions">
        {/* Opens the original job advert in a new tab. */}
        {application.jobUrl && (
          <a className="button-link primary" href={application.jobUrl} target="_blank" rel="noreferrer">
            Open job ad
          </a>
        )}

        {/* Change the status right here, like moving a card on the board. */}
        <select
          value={application.status}
          onChange={(e) => onStatusChange(application, e.target.value as ApplicationStatus)}
          aria-label="Application status"
        >
          {STATUSES.map((status) => (
            <option key={status} value={status}>
              {status}
            </option>
          ))}
        </select>

        <button type="button" onClick={() => onEdit(application)}>
          Edit
        </button>
        <button type="button" className="danger" onClick={() => onDelete(application)}>
          Delete
        </button>
      </div>

      <div className="detail-block">
        <h3>Job details</h3>
        <ul className="detail-facts">
          <li>
            <strong>Status</strong>
            <span className={`badge badge-${application.status}`}>{application.status}</span>
          </li>
          <li>
            <strong>Pay</strong>
            <span>{application.salaryRange ?? 'Not provided'}</span>
          </li>
          <li>
            <strong>Location</strong>
            <span>{application.location ?? 'Not provided'}</span>
          </li>
          <li>
            <strong>Date applied</strong>
            <span>
              {application.dateApplied ? new Date(application.dateApplied).toLocaleDateString() : 'Not applied yet'}
            </span>
          </li>
        </ul>
      </div>

      {application.notes && (
        <div className="detail-block">
          <h3>Notes</h3>
          <p className="pre">{application.notes}</p>
        </div>
      )}

      <div className="detail-block">
        <h3>AI analysis</h3>
        {/* "key" gives each job its own fresh AnalysisView, so results never leak between jobs. */}
        <AnalysisView key={application.id} application={application} onAnalysed={onAnalysed} />
      </div>

      <div className="detail-block">
        <h3>Full job description</h3>
        {application.jobDescription ? (
          <p className="pre">{application.jobDescription}</p>
        ) : (
          <p className="muted">No description saved yet. Click Edit and paste the job advert.</p>
        )}
      </div>
    </section>
  );
}