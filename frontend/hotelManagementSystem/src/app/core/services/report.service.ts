import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { OccupancyRoom, RevenueReport, TopRoom } from '../models/report';

@Injectable({
  providedIn: 'root',
})
export class ReportService {
  private readonly reportsUrl = `${environment.baseUrl}/api/reports`;

  constructor(private http: HttpClient) {}

  getTopRooms(take: number = 5): Observable<TopRoom[]> {
    const params = new HttpParams().set('take', take);
    return this.http.get<TopRoom[]>(`${this.reportsUrl}/top-rooms`, { params });
  }

  getRevenue(from: string, to: string): Observable<RevenueReport> {
    const params = new HttpParams().set('from', from).set('to', to);
    return this.http.get<RevenueReport>(`${this.reportsUrl}/revenue`, {
      params,
    });
  }

  getOccupancy(from: string, to: string): Observable<OccupancyRoom[]> {
    const params = new HttpParams().set('from', from).set('to', to);
    return this.http.get<OccupancyRoom[]>(`${this.reportsUrl}/occupancy`, {
      params,
    });
  }
}
