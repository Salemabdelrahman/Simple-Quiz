import { CommonModule } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { Router } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { ProgressSpinnerModule } from 'primeng/progressspinner';
import { TableModule } from 'primeng/table';
import { PaginatedHistory, QuizHistoryItem } from '../../../core/models/quiz.models';
import { QuizService } from '../../../core/services/quiz.service';

@Component({
  selector: 'app-quiz-history',
  imports: [CommonModule, TableModule, ButtonModule, ProgressSpinnerModule],
  templateUrl: './quiz-history.html',
  styleUrl: './quiz-history.scss',
})
export class QuizHistory implements OnInit {
  // Services
  private quizService = inject(QuizService);
  private router = inject(Router);

  // Variables
  loading = signal(true);
  history = signal<PaginatedHistory | null>(null);
  pageSize = 10;

  ngOnInit(): void {
    // p-table lazy load will automatically trigger load() on init
  }

  // ========= Load History ========
  load(page: number): void {
    this.loading.set(true);
    this.quizService.getHistory(page, this.pageSize).subscribe({
      next: (h) => {
        this.history.set(h);
        this.loading.set(false);
      },
      error: () => this.loading.set(false),
    });
  }

  onPage(event: any): void {
    const first = event.first ?? 0;
    const rows = event.rows ?? this.pageSize;
    const page = rows > 0 ? Math.floor(first / rows) + 1 : 1;
    this.load(page);
  }

  viewResult(item: QuizHistoryItem): void {
    this.router.navigate(['/quiz/result', item.sessionId]);
  }

  formatTime(seconds: number): string {
    const m = Math.floor(seconds / 60)
      .toString()
      .padStart(2, '0');
    const s = (seconds % 60).toString().padStart(2, '0');
    return `${m}:${s}`;
  }

  gradeClass(grade: string): string {
    const map: Record<string, string> = {
      Excellent: 'excellent',
      Good: 'good',
      Average: 'average',
      'Needs Improvement': 'needs-improvement',
    };
    return map[grade] ?? '';
  }
}
