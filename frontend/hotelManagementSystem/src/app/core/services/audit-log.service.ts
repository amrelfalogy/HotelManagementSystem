import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuditLog } from '../models/audit-log';

@Injectable({
  providedIn: 'root',
})
export class AuditLogService {
  private readonly auditLogsUrl = `${environment.baseUrl}/api/audit-logs`;

  constructor(private http: HttpClient) {}

  getAuditLogs(): Observable<AuditLog[]> {
    return this.http.get<AuditLog[]>(this.auditLogsUrl);
  }
}
