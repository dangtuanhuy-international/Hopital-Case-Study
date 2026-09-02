export type EntityRecord = Record<string, unknown> & { id?: string };
export interface PagedResult<T> { items: T[]; pageNumber?: number; pageSize?: number; totalCount?: number; total?: number }
export interface ApiError { status?: number; code?: string; message: string; validationErrors?: Record<string, string[]>; correlationId?: string }
export interface ResourceDefinition { entity: string; route: string; group: string; audience: 'admin' | 'both' }
export interface AuthProfile { name?: string; roles: string[]; permissions: string[]; claims: Array<{ type: string; value: string }> }
