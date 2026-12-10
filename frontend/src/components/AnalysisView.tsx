// THE AI ANALYSIS CONTENT for ONE job: the "Analyse" button and the results
// (match score, skills, tailored CV bullets, cover letter, interview questions).
// It is used inside the details pane, and inside the pop-up on the Board page.
import { useEffect, useState } from 'react';
import { ApiError } from '../api/client';
import { getAnalysis, runAnalysis } from '../api/analysis';
import type { AnalysisResponse } from '../api/analysis';
import type { JobApplication } from '../types';
import { scoreClass } from '../utils/score';

interface Props {
  application: JobApplication;
  // Optional: called with the new score after an analysis runs, so the job list can update.
  onAnalysed?: (score: number) => void;
}

// The API sends UTC times that may arrive without a "Z" at the end.
// Without it the browser would read them as local time, so we add it.
function formatTime(value: string): string {
  const utc = value.endsWith('Z') ? value : `${value}Z`;
  return new Date(utc).toLocaleString();
}

export default function AnalysisView({ application, onAnalysed }: Props) {
  const [analysis, setAnalysis] = useState<AnalysisResponse | null>(null);
  const [loading, setLoading] = useState(true); // loading the SAVED analysis
  const [running, setRunning] = useState(false); // running a NEW analysis
  const [error, setError] = useState<string | null>(null);
  const [copied, setCopied] = useState(false);

  // Look for a saved analysis for this job when the view appears.
  useEffect(() => {
    getAnalysis(application.id)
      .then(setAnalysis)
      .catch(() => setError('Could not load the saved analysis. Is the API running?'))
      .finally(() => setLoading(false));
  }, [application.id]);

  async function handleRun() {
    setRunning(true);
    setError(null);
    try {
      const response = await runAnalysis(application.id);
      setAnalysis(response);
      onAnalysed?.(response.result.matchScore); // tell the parent, so the list badge updates
    } catch (err) {
      // The API's messages are friendly: "Save your CV on the My CV page first." etc.
      setError(err instanceof ApiError ? err.message : 'Could not run the analysis. Is the API running?');
    } finally {
      setRunning(false);
    }
  }

  async function handleCopy() {
    if (!analysis) return;
    try {
      await navigator.clipboard.writeText(analysis.result.coverLetter);
      setCopied(true);
      window.setTimeout(() => setCopied(false), 2000);
    } catch {
      setError('Could not copy to the clipboard.');
    }
  }

  const result = analysis?.result;

  return (
    <div className="analysis">
      {loading && <p className="muted">Loading...</p>}

      {!loading && !analysis && (
        <p className="muted">
          No analysis yet. The AI compares your saved CV with the job description of this application.
        </p>
      )}

      <div className="analysis-actions">
        <button type="button" className="primary" onClick={handleRun} disabled={loading || running}>
          {running ? 'Analysing...' : analysis ? 'Run again' : 'Analyse this job'}
        </button>
        {analysis && <span className="muted">Last run: {formatTime(analysis.createdAt)}</span>}
      </div>

      {error && (
        <div className="error" role="alert">
          {error}
        </div>
      )}

      {analysis && result && (
        <>
          {/* Be honest about the demo AI, so nobody mistakes sample output for the real thing. */}
          {analysis.provider === 'Fake' && (
            <div className="info-banner">
              Demo AI: this result comes from a built-in keyword matcher, not a real AI model. A real AI
              service will write much better text.
            </div>
          )}

          <section>
            <h4>Match score</h4>
            <div className={`score ${scoreClass(result.matchScore)}`}>
              <span className="score-number">{result.matchScore}%</span>
              <div className="score-bar">
                <div className="score-fill" style={{ width: `${result.matchScore}%` }} />
              </div>
            </div>
          </section>

          <section>
            <h4>Skills the job asks for</h4>
            <div className="chips">
              {result.matchedSkills.map((skill) => (
                <span key={skill} className="chip chip-have">
                  ✓ {skill}
                </span>
              ))}
              {result.missingSkills.map((skill) => (
                <span key={skill} className="chip chip-missing">
                  + {skill}
                </span>
              ))}
              {result.matchedSkills.length === 0 && result.missingSkills.length === 0 && (
                <span className="muted">No known skills were found in the job description.</span>
              )}
            </div>
            <p className="muted legend">Green = on your CV. Orange = missing from your CV.</p>
          </section>

          <section>
            <h4>Suggested CV bullet points</h4>
            {result.tailoredBullets.length === 0 ? (
              <p className="muted">No suggestions this time.</p>
            ) : (
              <ul className="bullets">
                {result.tailoredBullets.map((bullet, index) => (
                  <li key={index} className="bullet">
                    <p>{bullet.text}</p>
                    {/* The checkmark is only shown when OUR API confirmed the evidence is in the CV. */}
                    <p className={`evidence ${bullet.evidenceVerified ? 'verified' : 'unverified'}`}>
                      {bullet.evidenceVerified ? '✓ Verified in your CV: ' : '⚠ Could not verify this in your CV: '}
                      <q>{bullet.evidenceFromCv}</q>
                    </p>
                  </li>
                ))}
              </ul>
            )}
          </section>

          <section>
            <div className="section-header">
              <h4>Cover letter draft</h4>
              <button type="button" onClick={handleCopy}>
                {copied ? 'Copied!' : 'Copy'}
              </button>
            </div>
            <pre className="letter">{result.coverLetter}</pre>
          </section>

          <section>
            <h4>Likely interview questions</h4>
            <ul className="questions">
              {result.interviewQuestions.map((question, index) => (
                <li key={index}>{question}</li>
              ))}
            </ul>
          </section>
        </>
      )}
    </div>
  );
}