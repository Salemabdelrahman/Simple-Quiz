import { CommonModule } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { Router } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { ProgressSpinnerModule } from 'primeng/progressspinner';
import { DashboardData } from '../../core/models/quiz.models';
import { QuizService } from '../../core/services/quiz.service';

@Component({
  selector: 'app-dashboard',
  imports: [CommonModule, ButtonModule, ProgressSpinnerModule],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss',
})
export class Dashboard implements OnInit {
  // Services
  private quizService = inject(QuizService);
  private router = inject(Router);

  // Variables
  loading = signal(true);
  starting = signal(false);
  data = signal<DashboardData | null>(null);
  startError = signal('');

  ngOnInit(): void {
    // Fetch dashboard data on component initialization
    this.quizService.getDashboard().subscribe({
      next: (res) => {
        this.data.set(res);
        this.loading.set(false);
      },
      error: (err) => {
        console.error('Error fetching dashboard data:', err);
        this.loading.set(false);
      },
    });
  }

  // Start a new quiz
  startQuiz(): void {
    this.starting.set(true);
    this.startError.set('');

    this.quizService.startQuiz().subscribe({
      next: (res) => {
        // Navigate to the active quiz page with the new quiz ID
        this.router.navigate(['/quiz/active'], { state: { session: res } });
      },
      error: (err) => {
        console.error('Error starting quiz:', err);
        this.startError.set(err.error?.title ?? 'Failed to start quiz.');
        this.starting.set(false);
      },
    });
  }

  // grade Class
  gradeClass(grade: string | null): string {
    const gradeMap: Record<string, string> = {
      Excellent: 'excellent',
      Good: 'good',
      Average: 'average',
      'Needs Improvement': 'needs-improvement',
    };
    return gradeMap[grade ?? ''] ?? '';
  }
}
