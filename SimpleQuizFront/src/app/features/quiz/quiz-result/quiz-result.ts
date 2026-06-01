import { CommonModule } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { ProgressSpinnerModule } from 'primeng/progressspinner';
import { QuizService } from '../../../core/services/quiz.service';
import { QuizResult as QuizResultModel } from '../../../core/models/quiz.models';

@Component({
  selector: 'app-quiz-result',
  imports: [CommonModule, ButtonModule, ProgressSpinnerModule],
  templateUrl: './quiz-result.html',
  styleUrl: './quiz-result.scss',
})
export class QuizResult implements OnInit {
  // Services
  private quizService = inject(QuizService);
  private route = inject(ActivatedRoute);
  protected router = inject(Router);

  // Variables
  loading = signal(true);
  starting = signal(false);
  result = signal<QuizResultModel | null>(null);

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id')!;
    this.quizService.getResult(id).subscribe({
      next: (r) => {
        this.result.set(r);
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
        this.router.navigate(['/dashboard']);
      },
    });
  }

  // ========= Start New Quiz ========
  startNew(): void {
    this.starting.set(true);
    inject(QuizService)
      .startQuiz()
      .subscribe({
        next: (res) => this.router.navigate(['/quiz/active'], { state: { session: res } }),
        error: (err) => {
          alert(err.error?.title ?? 'Failed to start quiz.');
          this.starting.set(false);
        },
      });
  }

  // ========= Time Formatting ========
  formatTime(seconds: number): string {
    const m = Math.floor(seconds / 60)
      .toString()
      .padStart(2, '0');
    const s = (seconds % 60).toString().padStart(2, '0');
    return `${m}:${s}`;
  }

  // ========= Grade Class for styling ========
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
