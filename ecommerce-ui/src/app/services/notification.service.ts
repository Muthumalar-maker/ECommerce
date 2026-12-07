import { Injectable, signal } from '@angular/core';

export interface NotificationMessage {
  text: string;
  type: 'success' | 'error';
}

@Injectable({ providedIn: 'root' })
export class NotificationService {
  readonly message = signal<NotificationMessage | null>(null);
  private timeoutId: ReturnType<typeof setTimeout> | undefined;

  show(text: string, type: NotificationMessage['type']): void {
    if (this.timeoutId) {
      clearTimeout(this.timeoutId);
    }

    this.message.set({ text, type });
    this.timeoutId = setTimeout(() => this.dismiss(), 4500);
  }

  dismiss(): void {
    if (this.timeoutId) {
      clearTimeout(this.timeoutId);
      this.timeoutId = undefined;
    }

    this.message.set(null);
  }
}
