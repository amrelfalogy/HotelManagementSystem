import { Component } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { finalize } from 'rxjs';
import { AuditLog } from '../../core/models/audit-log';
import { AuditLogService } from '../../core/services/audit-log.service';

@Component({
  selector: 'app-audit-log',
  standalone: true,
  imports: [CommonModule, DatePipe],
  templateUrl: './audit-log.component.html',
  styleUrl: './audit-log.component.css',
})
export class AuditLogComponent {
  isLoading = false;
  errorMessage = '';
  logs: AuditLog[] = [];

  constructor(private auditLogService: AuditLogService) {}

  ngOnInit(): void {
    this.loadLogs();
  }

  loadLogs(): void {
    this.isLoading = true;
    this.errorMessage = '';
    this.auditLogService
      .getAuditLogs()
      .pipe(finalize(() => (this.isLoading = false)))
      .subscribe({
        next: (logs) => {
          this.logs = logs;
        },
        error: (error: { error?: { message?: string }; status?: number }) => {
          this.errorMessage = this.getErrorMessage(error);
        },
      });
  }

  private getErrorMessage(error: {
    error?: { message?: string };
    status?: number;
  }): string {
    return (
      error.error?.message ||
      (error.status === 0
        ? 'The server is unavailable.'
        : 'Could not load audit logs.')
    );
  }
}
