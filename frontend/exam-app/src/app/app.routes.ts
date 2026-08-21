import { Routes } from '@angular/router';
import { QuestionList } from './pages/question-list/question-list';
import { QuestionCreate } from './pages/question-create/question-create';

export const routes: Routes = [
  { path: 'questions', component: QuestionList },
  { path: 'question-create', component: QuestionCreate },
  { path: '', redirectTo: 'questions', pathMatch: 'full' },
  { path: '**', redirectTo: 'questions' },
];
