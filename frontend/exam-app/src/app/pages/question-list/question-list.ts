import { Component, inject, OnInit, signal } from '@angular/core';
import { Question } from '../../models/question.model';
import { QuestionService } from '../../services/question';
import { RouterLink } from '@angular/router';
import { ConfirmDialog } from '../../shared/confirm-dialog/confirm-dialog';

interface DeleteTarget {
  question: Question;
  no: number;
}

@Component({
  imports: [RouterLink, ConfirmDialog],
  selector: 'app-question-list',
  styleUrl: './question-list.scss',
  templateUrl: './question-list.html',
})
export class QuestionList implements OnInit {
  private readonly questionService = inject(QuestionService);
  readonly questions = signal<Question[]>([]);
  readonly isLoading = signal(false);
  readonly errorMessage = signal('');

  /** ข้อสอบที่รอการยืนยันลบ */
  readonly deleteTarget = signal<DeleteTarget | null>(null);
  readonly isDeleting = signal(false);

  ngOnInit(): void {
    this.loadQuestions();
  }

  loadQuestions(): void {
    this.isLoading.set(true);
    this.errorMessage.set('');

    this.questionService.getAll().subscribe({
      next: (questions) => {
        this.questions.set(questions);
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set('ไม่สามารถโหลดข้อมูลข้อสอบได้');
        this.isLoading.set(false);
      },
    });
  }

  openDeleteConfirm(question: Question, no: number): void {
    this.deleteTarget.set({ question, no });
  }

  closeDeleteConfirm(): void {
    this.deleteTarget.set(null);
  }

  confirmDelete(): void {
    const target = this.deleteTarget();

    if (!target) {
      return;
    }

    this.isDeleting.set(true);
    this.errorMessage.set('');

    this.questionService.delete(target.question.id).subscribe({
      next: () => {
        this.isDeleting.set(false);
        this.closeDeleteConfirm();
        this.loadQuestions();
      },
      error: () => {
        this.isDeleting.set(false);
        this.closeDeleteConfirm();
        this.errorMessage.set('ไม่สามารถลบข้อสอบได้');
      },
    });
  }
}
