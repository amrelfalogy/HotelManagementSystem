import { of } from 'rxjs';
import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AuditLogService } from '../../core/services/audit-log.service';
import { AuditLogComponent } from './audit-log.component';

describe('AuditLogComponent', () => {
  let component: AuditLogComponent;
  let fixture: ComponentFixture<AuditLogComponent>;
  let auditLogService: jasmine.SpyObj<AuditLogService>;

  beforeEach(async () => {
    auditLogService = jasmine.createSpyObj<AuditLogService>('AuditLogService', [
      'getAuditLogs',
    ]);
    auditLogService.getAuditLogs.and.returnValue(
      of([
        {
          id: 1,
          action: 'Create Room',
          entityName: 'Room',
          entityId: 10,
          userId: 5,
          actionDate: '2026-08-22T10:00:00Z',
          details: 'Room 101 was created.',
        },
      ]),
    );

    await TestBed.configureTestingModule({
      imports: [AuditLogComponent],
      providers: [{ provide: AuditLogService, useValue: auditLogService }],
    }).compileComponents();

    fixture = TestBed.createComponent(AuditLogComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should load audit logs from the service', () => {
    expect(auditLogService.getAuditLogs).toHaveBeenCalled();
    expect(component.logs.length).toBe(1);
    expect(component.logs[0].action).toBe('Create Room');
  });
});
