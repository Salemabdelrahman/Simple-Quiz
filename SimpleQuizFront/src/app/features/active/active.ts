import { Component, inject, OnInit, OnDestroy, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { StartQuizResponse, QuizQuestion, SubmitAnswer } from '../../core/models/quiz.models';
import { QuizService } from '../../core/services/quiz.service';

@Component({
  selector: 'app-active',
  imports: [CommonModule, ButtonModule],
  templateUrl: './active.html',
  styleUrl: './active.scss',
})
export class Active implements OnInit, OnDestroy {
  // Services
  private quizService = inject(QuizService);
  private router = inject(Router);

  // Variables

  letters = ['A', 'B', 'C', 'D', 'E']; // For displaying option letters

  session = signal<StartQuizResponse | null>(null); // Current quiz session data
  currentIndex = signal(0); // number of current question
  answers = signal<Map<string, string | null>>(new Map()); // Store user's answers with question ID
  timeLeft = signal(0); // Time left for the current question
  submitting = signal(false); // Is the exam being sent out now or not?

  private timer?: ReturnType<typeof setInterval>; // Timer reference for clearing on destroy

  //  ngOnInit
  ngOnInit(): void {
    const state = history.state as { session: StartQuizResponse } | undefined;
    if (state?.session) {
      this.session.set(state.session);
      this.timeLeft.set(state.session.timeLimitSeconds);
      this.startTimer();
    } else {
      // No session found in router state — redirect to Dashboard
      this.router.navigate(['/dashboard']);
    }
  }

  // Start the countdown timer for the quiz
  ngOnDestroy(): void {
    this.stopTimer();
  }

  // ======== Timer ========
  private startTimer(): void {
    this.timer = setInterval(() => {
      const t = this.timeLeft() - 1;
      this.timeLeft.set(t);
      if (t <= 0) {
        this.stopTimer();
        this.submitQuiz(); // Auto-submit when time runs out
      }
    }, 1000);
  }

  private stopTimer(): void {
    if (this.timer) clearInterval(this.timer);
  }

  // formattedTime to display in mm:ss format
  formattedTime(): string {
    const t = Math.max(0, this.timeLeft());
    const m = Math.floor(t / 60)
      .toString()
      .padStart(2, '0');
    const s = (t % 60).toString().padStart(2, '0');
    return `${m}:${s}`;
  }

  // timerClass to change color based on time left
  timerClass(): string {
    const t = this.timeLeft();
    if (t <= 60) return 'danger';
    if (t <= 180) return 'warning';
    return '';
  }

  // ======== Navigation ========
  // Get the current question based on the current index
  currentQuestion(): QuizQuestion | null {
    // Get the current question based on the current index
    return this.session()?.questions[this.currentIndex()] ?? null;
  }

  // Go to the next question
  progressPercent(): number {
    const total = this.session()?.questions.length ?? 1;
    return ((this.currentIndex() + 1) / total) * 100;
  }

  // Go to the previous question
  prev(): void {
    if (this.currentIndex() > 0) this.currentIndex.update((i) => i - 1);
  }

  // Go to the next question
  next(): void {
    const total = this.session()?.questions.length ?? 0;
    if (this.currentIndex() < total - 1) this.currentIndex.update((i) => i + 1);
  }

  // Go to a specific question
  goTo(i: number): void {
    this.currentIndex.set(i);
  }

  // ======== Answers ========
  // To select an option for the current question
  selectOption(optionId: string): void {
    const qId = this.currentQuestion()?.id;
    if (!qId) return;
    const map = new Map(this.answers());
    map.set(qId, optionId);
    this.answers.set(map);
  }

  // To check if a specific option is selected for the current question
  isSelected(optionId: string): boolean {
    const qId = this.currentQuestion()?.id;
    return qId ? this.answers().get(qId) === optionId : false;
  }

  // To check if the current question has been answered
  isAnswered(questionId: string): boolean {
    return this.answers().has(questionId);
  }

  // ======== Submit ========
  submitQuiz(): void {
    this.stopTimer();
    this.submitting.set(true);

    const sessionId = this.session()!.sessionId;
    const submitAnswers: SubmitAnswer[] = (this.session()?.questions ?? []).map((q) => ({
      questionId: q.id,
      selectedOptionId: this.answers().get(q.id) ?? null,
    }));

    this.quizService.submitQuiz({ quizSessionId: sessionId, answers: submitAnswers }).subscribe({
      next: (result) => this.router.navigate(['/quiz/result', result.sessionId]),
      error: (err) => {
        alert(err.error?.title ?? 'Submit failed.');
        this.submitting.set(false);
      },
    });
  }
}
