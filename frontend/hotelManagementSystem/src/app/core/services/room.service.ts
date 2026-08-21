import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Room, RoomRequest } from '../models/room';

@Injectable({ providedIn: 'root' })
export class RoomService {
  private readonly roomsUrl = `${environment.baseUrl}/api/rooms`;

  constructor(private http: HttpClient) {}

  getRooms(): Observable<Room[]> {
    return this.http.get<Room[]>(this.roomsUrl);
  }

  getAvailableRooms(filters?: { roomType?: string; minPrice?: number; maxPrice?: number; from?: string; to?: string }): Observable<Room[]> {
    let params = new HttpParams();
    if (filters?.roomType) params = params.set('roomType', filters.roomType);
    if (filters?.minPrice !== undefined) params = params.set('minPrice', filters.minPrice);
    if (filters?.maxPrice !== undefined) params = params.set('maxPrice', filters.maxPrice);
    if (filters?.from) params = params.set('from', filters.from);
    if (filters?.to) params = params.set('to', filters.to);
    return this.http.get<Room[]>(`${this.roomsUrl}/available`, { params });
  }

  createRoom(room: RoomRequest): Observable<{ message: string; roomId: number }> {
    return this.http.post<{ message: string; roomId: number }>(this.roomsUrl, room);
  }

  updateRoom(id: number, room: RoomRequest): Observable<void> {
    return this.http.put<void>(`${this.roomsUrl}/${id}`, room);
  }

  deleteRoom(id: number): Observable<void> {
    return this.http.delete<void>(`${this.roomsUrl}/${id}`);
  }
}
