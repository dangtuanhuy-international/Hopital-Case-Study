import axios, { AxiosError, AxiosHeaders, type InternalAxiosRequestConfig } from 'axios';
import { runtimeConfig } from './config';
import type { ApiError } from './types';
import { authService } from './auth';

declare module 'axios' { export interface InternalAxiosRequestConfig { _retry?: boolean } }
export const apiClient = axios.create({ baseURL: runtimeConfig.apiBaseUrl, timeout: 30000, withCredentials: true, headers: { Accept: 'application/json' } });
let refreshPromise: Promise<void> | null = null;

apiClient.interceptors.request.use(async (config: InternalAxiosRequestConfig) => {
  config.headers = AxiosHeaders.from(config.headers);
  config.headers.set('X-Correlation-ID', crypto.randomUUID());
  if (config.data instanceof FormData) config.headers.delete('Content-Type');
  if (!['get','head','options'].includes((config.method ?? 'get').toLowerCase())) config.headers.set('X-CSRF-TOKEN', await authService.csrf());
  return config;
});

apiClient.interceptors.response.use(r => r, async (error: AxiosError) => {
  const original = error.config;
  if (error.response?.status === 401 && original && !original._retry && !original.url?.includes('/bff/refresh')) {
    original._retry = true;
    refreshPromise ??= authService.refresh().finally(() => { refreshPromise = null; });
    try { await refreshPromise; return apiClient(original); } catch { authService.clear(); if (!location.pathname.includes('/login')) authService.login(); }
  }
  if (error.response?.status === 403 && location.pathname !== '/403') window.location.assign('/403');
  const body = (error.response?.data ?? {}) as Record<string, unknown>;
  const normalized: ApiError = { status: error.response?.status, code: String(body.code ?? ''), message: String(body.detail ?? body.title ?? (error.code === 'ECONNABORTED' ? 'The request timed out.' : error.message || 'Request failed.')), validationErrors: (body.errors ?? body.validationErrors) as Record<string,string[]>|undefined, correlationId: String(body.correlationId ?? error.response?.headers['x-correlation-id'] ?? '') };
  return Promise.reject(normalized);
});

export const __httpTest = { get refreshPending() { return Boolean(refreshPromise); } };
