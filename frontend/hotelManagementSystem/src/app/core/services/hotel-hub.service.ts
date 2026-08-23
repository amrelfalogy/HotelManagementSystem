import { Injectable } from '@angular/core';
import {
  HubConnection,
  HubConnectionBuilder,
  HubConnectionState,
  LogLevel,
} from '@microsoft/signalr';
import { Observable, Subject } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuthService } from './auth.service';
import { HotelEvent, HotelEventName } from '../models/hotel-event';

@Injectable({ providedIn: 'root' })
export class HotelHubService {
  private connection: HubConnection | null = null;
  private eventSubject = new Subject<HotelEvent>();

  events$: Observable<HotelEvent> = this.eventSubject.asObservable();

  constructor(private authService: AuthService) {}

  start(): void {
    if (!this.authService.isAuthenticated() || this.connection) {
      return;
    }

    this.connection = new HubConnectionBuilder()
      .withUrl(environment.hubUrl, {
        accessTokenFactory: () => this.authService.getToken() ?? '',
      })
      .withAutomaticReconnect()
      .configureLogging(LogLevel.Warning)
      .build();

    this.registerEvents(this.connection);

    void this.connection.start().catch(() => {
      this.connection = null;
    });
  }

  stop(): void {
    if (!this.connection) {
      return;
    }

    const connection = this.connection;
    this.connection = null;
    void connection.stop();
  }

  private registerEvents(connection: HubConnection): void {
    const events: HotelEventName[] = [
      'RoomCreated',
      'RoomUpdated',
      'RoomDeleted',
      'ReservationCreated',
      'ReservationCancelled',
    ];

    events.forEach((name) => {
      connection.on(
        name,
        (event: {
          roomId?: number;
          reservationId?: number;
          userId: number;
        }) => {
          this.eventSubject.next({ name, ...event });
        },
      );
    });
  }
}
