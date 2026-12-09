// API FUNCTIONS FOR THE AI ANALYSIS
// The types below match the C# classes AnalysisResult / AnalysisResponse.
import { ApiError, apiRequest } from './client';

// One suggested CV bullet, with proof from the real CV.
export interface TailoredBullet {
  text: string;
  evidenceFromCv: string;
  evidenceVerified: boolean; // set by OUR API (never by the AI): is the evidence really in the CV?
}

export interface AnalysisResult {
  matchScore: number; // 0 to 100
  matchedSkills: string[];
  missingSkills: string[];
  tailoredBullets: TailoredBullet[];
  coverLetter: string;
  interviewQuestions: string[];
}

export interface AnalysisResponse {
  applicationId: number;
  result: AnalysisResult;
  provider: string; // "Fake" for the demo AI
  createdAt: string;
}

// GET: the saved analysis. If there isn't one yet the API answers 404,
// and we turn that into null ("nothing yet") instead of an error.
export async function getAnalysis(applicationId: number): Promise<AnalysisResponse | null> {
  try {
    return await apiRequest<AnalysisResponse>(`/api/applications/${applicationId}/analysis`);
  } catch (err) {
    if (err instanceof ApiError && err.status === 404) {
      return null;
    }
    throw err;
  }
}

// POST: run a new analysis (and save it).
export const runAnalysis = (applicationId: number) =>
  apiRequest<AnalysisResponse>(`/api/applications/${applicationId}/analysis`, { method: 'POST' });