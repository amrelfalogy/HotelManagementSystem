import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  CreateReservationRequest,
  Reservation,
  ReservationFilters,
} from '../models/reservation';

@Injectable({ providedIn: 'root' })
export class ReservationService {
  private reservationsUrl = `${environment.baseUrl}/api/reservations`;

  constructor(private http: HttpClient) {}

  getReservations(filters?: ReservationFilters): Observable<Reservation[]> {
    let params = new HttpParams();
    Object.entries(filters ?? {}).forEach(([key, value]) => {
      if (value) params = params.set(key, value);
    });
    return this.http.get<Reservation[]>(this.reservationsUrl, { params });
  }

  getReservation(id: number): Observable<Reservation> {
    return this.http.get<Reservation>(`${this.reservationsUrl}/${id}`);
  }

  createReservation(
    request: CreateReservationRequest,
  ): Observable<{ message: string; reservationId: number }> {
    return this.http.post<{ message: string; reservationId: number }>(
      this.reservationsUrl,
      request,
    );
  }

  cancelReservation(id: number): Observable<void> {
    return this.http.patch<void>(`${this.reservationsUrl}/${id}/cancel`, {});
  }
}
