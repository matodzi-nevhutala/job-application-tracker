// A tiny helper shared by the analysis view and the job list.
// Colour band for a match score: green 70+, orange 40-69, red below 40.
// The result is a CSS class name (see index.css).
export function scoreClass(score: number): string {
  if (score >= 70) return 'score-high';
  if (score >= 40) return 'score-mid';
  return 'score-low';
}