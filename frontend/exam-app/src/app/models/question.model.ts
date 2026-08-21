export interface Choice {
  choiceNo: number;
  choiceText: string;
}

export interface Question {
  id: number;
  questionText: string;
  choices: Choice[];
}

export interface CreateQuestionRequest {
  questionText: string;
  choices: string[];
}
