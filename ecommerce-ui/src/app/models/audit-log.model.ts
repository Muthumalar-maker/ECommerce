export interface AuditLog extends Record<string, unknown> {
  auditId: number;
  entityName: string;
  entityId: number;
  action: string;
  details: string | null;
  createdAt: string;
}
