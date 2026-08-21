import { Component, inject, OnInit, signal } from '@angular/core';
import { Question } from '../../models/question.model';
import { QuestionService } from '../../services/question';
import { RouterLink } from '@angular/router';

@Component({
  imports: [RouterLink],
  selector: 'app-question-list',
  styleUrl: './question-list.scss',
  templateUrl: './question-list.html',
})
export class QuestionList implements OnInit {
  private readonly questionService = inject(QuestionService);
  readonly questions = signal<Question[]>([]);
  readonly isLoading = signal(false);
  readonly errorMessage = signal('');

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
}
