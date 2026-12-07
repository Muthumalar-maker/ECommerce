import { Component, EventEmitter, Input, Output } from '@angular/core';

@Component({
  selector: 'app-confirm-dialog',
  template: `
    <div class="dialog-backdrop" (click)="cancelled.emit()">
      <section
        class="confirm-dialog"
        role="alertdialog"
        aria-modal="true"
        [attr.aria-label]="title"
        (click)="$event.stopPropagation()"
      >
        <div class="dialog-icon"><i class="bi bi-exclamation-triangle"></i></div>
        <h2>{{ title }}</h2>
        <p>{{ message }}</p>
        <div class="dialog-actions">
          <button type="button" class="btn btn-light" (click)="cancelled.emit()">Cancel</button>
          <button type="button" class="btn btn-danger" (click)="confirmed.emit()">Delete</button>
        </div>
      </section>
    </div>
  `,
  styles: `
    .dialog-backdrop { position: fixed; z-index: 1080; inset: 0; display: grid; place-items: center; padding: 1rem; background: rgb(17 33 61 / 48%); }
    .confirm-dialog { width: min(100%, 410px); padding: 1.5rem; border-radius: .9rem; background: white; box-shadow: 0 20px 70px rgb(10 25 50 / 20%); text-align: center; }
    .dialog-icon { display: grid; width: 48px; height: 48px; margin: 0 auto .9rem; place-items: center; border-radius: 50%; background: #fff1e9; color: #d97735; font-size: 1.25rem; }
    h2 { margin: 0; color: #1c2f4d; font-size: 1.12rem; font-weight: 700; }
    p { margin: .55rem 0 1.3rem; color: #6f7c92; line-height: 1.55; }
    .dialog-actions { display: flex; justify-content: center; gap: .6rem; }
  `,
})
export class ConfirmDialogComponent {
  @Input() title = 'Confirm action';
  @Input() message = 'Are you sure you want to continue?';
  @Output() confirmed = new EventEmitter<void>();
  @Output() cancelled = new EventEmitter<void>();
}
