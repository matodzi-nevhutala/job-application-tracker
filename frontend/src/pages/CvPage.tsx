// THE "MY CV" PAGE
// You paste your master CV here once. Later, the AI feature compares it against job adverts.
import { useEffect, useState } from 'react';
import type { FormEvent } from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '../auth/useAuth';
import { ApiError } from '../api/client';
import { getCv, saveCv } from '../api/profile';

const MAX_LENGTH = 20000; // same limit as the API

export default function CvPage() {
  const { logout } = useAuth();

  const [cvText, setCvText] = useState('');
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [message, setMessage] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);

  // Load the saved CV once, when the page opens.
  useEffect(() => {
    getCv()
      .then((response) => setCvText(response.cvText ?? ''))
      .catch((err) => {
        if (err instanceof ApiError && err.status === 401) {
          logout(); // token expired, so go back to the login page
        } else {
          setError('Could not load your CV. Is the API running?');
        }
      })
      .finally(() => setLoading(false));
  }, [logout]);

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setSaving(true);
    setMessage(null);
    setError(null);

    try {
      await saveCv(cvText);
      setMessage('Your CV was saved.');
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Could not save your CV. Is the API running?');
    } finally {
      setSaving(false);
    }
  }

  return (
    <div className="page">
      <header className="topbar">
        <h1>My CV</h1>
        <div className="topbar-right">
          <Link to="/" className="nav-link">
            Back to board
          </Link>
        </div>
      </header>

      <main className="cv-content">
        <p className="muted">
          Paste your master CV as plain text. It is stored in your account only, and it is sent to the AI
          service only when you click &quot;Analyse&quot; on a job. Tip: leave out your ID number and home
          address, because the AI does not need them.
        </p>

        {loading ? (
          <p className="muted">Loading your CV...</p>
        ) : (
          <form className="cv-form" onSubmit={handleSubmit}>
            <textarea
              className="cv-textarea"
              rows={22}
              maxLength={MAX_LENGTH}
              placeholder="Paste your CV here: summary, skills, projects, education..."
              value={cvText}
              onChange={(e) => {
                setCvText(e.target.value);
                setMessage(null); // hide the old "saved" message once you start typing again
              }}
            />
            <div className="cv-footer">
              <span className="muted">
                {cvText.length.toLocaleString()} / {MAX_LENGTH.toLocaleString()} characters
              </span>
              <button type="submit" className="primary" disabled={saving}>
                {saving ? 'Saving...' : 'Save CV'}
              </button>
            </div>
          </form>
        )}

        {message && <div className="success">{message}</div>}
        {error && (
          <div className="error" role="alert">
            {error}
          </div>
        )}
      </main>
    </div>
  );
}