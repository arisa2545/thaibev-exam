import { Component, inject, signal } from '@angular/core';
import {
  AbstractControl,
  FormArray,
  FormBuilder,
  FormControl,
  ReactiveFormsModule,
  ValidationErrors,
  ValidatorFn,
  Validators,
} from '@angular/forms';
import { Router } from '@angular/router';
import { CreateQuestionRequest } from '../../models/question.model';
import { QuestionService } from '../../services/question';

const CHOICE_COUNT = 4;
const MIN_CHOICE_COUNT = 2;

function minFilledChoices(min: number): ValidatorFn {
  return (group: AbstractControl): ValidationErrors | null => {
    const choices = group.get('choices') as FormArray;
    const filled = choices.controls.filter(
      (control) => (control.value ?? '').trim().length > 0,
    ).length;

    return filled >= min ? null : { minChoices: { required: min, actual: filled } };
  };
}

@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-question-create',
  styleUrl: './question-create.scss',
  templateUrl: './question-create.html',
})
export class QuestionCreate {
  private readonly fb = inject(FormBuilder);
  private readonly questionService = inject(QuestionService);
  private readonly router = inject(Router);

  readonly minChoiceCount = MIN_CHOICE_COUNT;
  readonly isSaving = signal(false);
  readonly errorMessage = signal('');

  /** handle error ระดับฟอร์มที่จะแสดงหลังกดบันทึกแล้วเท่านั้น */
  readonly hasSubmitted = signal(false);

  readonly form = this.fb.group(
    {
      // pattern /\S/ validates non-whitespace characters
      questionText: ['', [Validators.required, Validators.pattern(/\S/)]],
      choices: this.fb.array(
        Array.from({ length: CHOICE_COUNT }, () => this.fb.control('')),
      ),
    },
    { validators: minFilledChoices(MIN_CHOICE_COUNT) },
  );

  get choices(): FormArray<FormControl<string | null>> {
    return this.form.controls.choices;
  }

  onSave(): void {
    this.hasSubmitted.set(true);

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const raw = this.form.getRawValue();
    const payload: CreateQuestionRequest = {
      questionText: (raw.questionText ?? '').trim(),
      choices: raw.choices
        .map((choice) => (choice ?? '').trim())
        .filter((choice) => choice.length > 0),
    };

    this.isSaving.set(true);
    this.errorMessage.set('');

    this.questionService.create(payload).subscribe({
      next: () => this.router.navigate(['/questions']),
      error: () => {
        this.errorMessage.set('บันทึกข้อสอบไม่สำเร็จ กรุณาลองใหม่อีกครั้ง');
        this.isSaving.set(false);
      },
    });
  }

  onCancel(): void {
    this.router.navigate(['/questions']);
  }
}
