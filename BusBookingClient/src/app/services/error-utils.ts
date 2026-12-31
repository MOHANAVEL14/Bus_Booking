import { HttpErrorResponse } from '@angular/common/http';

export function extractApiError(error: unknown, fallback = 'Something went wrong. Please try again.'): string {
  if (error instanceof HttpErrorResponse) {
    if (error.status === 0) {
      return 'Unable to reach the server. Please verify BusBookingAPI is running on http://localhost:5033.';
    }

    const body = error.error;
    if (body && typeof body === 'object') {
      if (typeof body.message === 'string' && body.message.trim().length > 0) {
        return body.message;
      }

      if (body.errors && typeof body.errors === 'object') {
        const messages = Object.values(body.errors)
          .flatMap((value) => (Array.isArray(value) ? value : [String(value)]))
          .filter((msg) => typeof msg === 'string' && msg.trim().length > 0);
        if (messages.length > 0) {
          return messages.join(' ');
        }
      }

      if (typeof body.title === 'string' && body.title.trim().length > 0) {
        return body.title;
      }
    }

    if (typeof body === 'string' && body.trim().length > 0) {
      return body;
    }
  }

  return fallback;
}
