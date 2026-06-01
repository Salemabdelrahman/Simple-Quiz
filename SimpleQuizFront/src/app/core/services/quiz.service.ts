import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  StartQuizResponse,
  SubmitQuizRequest,
  QuizResult,
  PaginatedHistory,
  DashboardData,
} from '../models/quiz.models';

@Injectable({ providedIn: 'root' })
export class QuizService {
  private readonly API = 'https://localhost:7237/api/quiz';

  constructor(private http: HttpClient) { }

  // -------------- Methods for Quiz Management --------------
  startQuiz(): Observable<StartQuizResponse> {
    return this.http.post<StartQuizResponse>(`${this.API}/start`, {});
  }

  submitQuiz(data: SubmitQuizRequest): Observable<QuizResult> {
    return this.http.post<QuizResult>(`${this.API}/submit`, data);
  }

  getResult(sessionId: string): Observable<QuizResult> {
    return this.http.get<QuizResult>(`${this.API}/${sessionId}/result`);
  }

  getHistory(page = 1, pageSize = 10): Observable<PaginatedHistory> {
    const params = new HttpParams()
      .set('page', page.toString())
      .set('pageSize', pageSize.toString());

    return this.http.get<PaginatedHistory>(`${this.API}/history`, { params });
  }

  getDashboard(): Observable<DashboardData> {
    return this.http.get<DashboardData>(`${this.API}/dashboard`);
  }
}
