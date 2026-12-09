// THE AI ANALYSIS POP-UP (used by the Board page).
// It is now just a window around <AnalysisView>, which holds the real content.
import AnalysisView from './AnalysisView';
import type { JobApplication } from '../types';

interface Props {
  application: JobApplication;
  onClose: () => void;
}

export default function AnalysisPanel({ application, onClose }: Props) {
  return (
    <div className="modal-backdrop">
      <div className="panel">
        <div className="panel-header">
          <div>
            <h2>AI analysis</h2>
            <p className="muted">
              {application.jobTitle} at {application.companyName}
            </p>
          </div>
          <button type="button" onClick={onClose}>
            Close
          </button>
        </div>

        <AnalysisView application={application} />
      </div>
    </div>
  );
}