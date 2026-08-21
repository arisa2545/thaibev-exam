import { Routes } from '@angular/router';
import { QuestionList } from './pages/question-list/question-list';

export const routes: Routes = [
  { path: 'questions', component: QuestionList },
  { path: '', redirectTo: 'questions', pathMatch: 'full' },
  { path: '**', redirectTo: 'questions' },
];
