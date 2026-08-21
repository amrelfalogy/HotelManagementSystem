export interface AuditLog {
  id: number;
  action: string;
  entityName: string;
  entityId: number;
  userId: number;
  actionDate?: string | Date | null;
  details?: string | null;
}
