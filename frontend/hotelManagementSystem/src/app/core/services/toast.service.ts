import { Injectable } from '@angular/core';
import { Observable, Subject } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class ToastService {
  private readonly messageSubject = new Subject<string>();

  readonly messages$: Observable<string> = this.messageSubject.asObservable();

  show(message: string): void {
    this.messageSubject.next(message);
  }
}
