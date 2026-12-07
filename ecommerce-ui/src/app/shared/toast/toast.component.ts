import { Component, inject } from '@angular/core';
import { NotificationService } from '../../services/notification.service';

@Component({
  selector: 'app-toast',
  template: `
    @if (notifications.message(); as notice) {
      <div class="toast-message" [class.error]="notice.type === 'error'" role="status">
        <i class="bi" [class.bi-check-circle-fill]="notice.type === 'success'" [class.bi-exclamation-circle-fill]="notice.type === 'error'"></i>
        <span>{{ notice.text }}</span>
        <button type="button" class="dismiss" aria-label="Dismiss notification" (click)="notifications.dismiss()">
          <i class="bi bi-x-lg"></i>
        </button>
      </div>
    }
  `,
  styles: `
    :host { position: fixed; z-index: 1090; top: 1rem; right: 1rem; }
    .toast-message { display: flex; max-width: min(440px, calc(100vw - 2rem)); align-items: center; gap: .7rem; padding: .9rem 1rem; border: 1px solid #c8ecda; border-radius: .7rem; background: #f0fbf5; box-shadow: 0 12px 35px rgb(22 41 74 / 14%); color: #24784e; }
    .toast-message.error { border-color: #f1ceca; background: #fff5f4; color: #ad453c; }
    .toast-message span { line-height: 1.4; }
    .dismiss { margin-left: .35rem; padding: .2rem; border: 0; background: transparent; color: inherit; opacity: .7; }
  `,
})
export class ToastComponent {
  readonly notifications = inject(NotificationService);
}
