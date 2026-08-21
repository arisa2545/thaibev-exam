import { Component, input, output } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-confirm-dialog',
  styleUrl: './confirm-dialog.scss',
  templateUrl: './confirm-dialog.html',
  host: {
    '(document:keydown.escape)': 'onCancel()',
  },
})
export class ConfirmDialog {
  readonly title = input('ยืนยันการทำรายการ');
  readonly message = input('');
  readonly detail = input('');
  readonly confirmText = input('ยืนยัน');
  readonly cancelText = input('ยกเลิก');
  readonly isProcessing = input(false);

  readonly confirmed = output<void>();
  readonly cancelled = output<void>();

  onConfirm(): void {
    if (this.isProcessing()) {
      return;
    }

    this.confirmed.emit();
  }

  onCancel(): void {
    if (this.isProcessing()) {
      return;
    }

    this.cancelled.emit();
  }
}
