export interface QuizOption {
  id: string;
  text: string;
}

export interface QuizQuestion {
  id: string;
  text: string;
  options: QuizOption[];
}

export interface StartQuizResponse {
  sessionId: string;
  startTime: string;
  timeLimitSeconds: number;
  questions: QuizQuestion[];
}

export interface SubmitAnswer {
  questionId: string;
  selectedOptionId: string | null;
}

export interface SubmitQuizRequest {
  quizSessionId: string;
  answers: SubmitAnswer[];
}

export interface QuizResultQuestion {
  questionId: string;
  questionText: string;
  selectedOptionText: string | null;
  correctOptionText: string;
  isCorrect: boolean;
}

export interface QuizResult {
  sessionId: string;
  score: number;
  totalQuestions: number;
  percentage: number;
  grade: string;
  timeTakenSeconds: number;
  startTime: string;
  endTime: string;
  questions: QuizResultQuestion[];
}

export interface QuizHistoryItem {
  sessionId: string;
  startTime: string;
  score: number;
  totalQuestions: number;
  percentage: number;
  grade: string;
  timeTakenSeconds: number;
}

export interface PaginatedHistory {
  items: QuizHistoryItem[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
}

export interface DashboardData {
  firstName: string;
  totalQuizzes: number;
  averageScore: number;
  bestScore: number;
  lastQuizDate: string | null;
  lastQuizGrade: string | null;
}
