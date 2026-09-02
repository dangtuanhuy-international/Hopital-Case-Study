import type { AxiosProgressEvent } from 'axios';
import { apiClient } from './http';
import { runtimeConfig } from './config';
import type { EntityRecord, PagedResult } from './types';

const endpoint = (route:string):string => route.startsWith('identity/') ? `${runtimeConfig.identityServerUrl}/api/v1/${route.slice(9)}` : `api/v1/${route}`;
export const resourceService = {
  async list(route:string, pageNumber=1, pageSize=20, signal?:AbortSignal) { const { data } = await apiClient.get<PagedResult<EntityRecord>|EntityRecord[]>(endpoint(route), { params: { pageNumber, pageSize }, signal }); return Array.isArray(data) ? { items:data, pageNumber, pageSize, totalCount:data.length } : data; },
  async get(route:string,id:string,signal?:AbortSignal) { return (await apiClient.get<EntityRecord>(`${endpoint(route)}/${id}`,{signal})).data; },
  async create(route:string,value:EntityRecord) { return (await apiClient.post<EntityRecord>(endpoint(route),value)).data; },
  async update(route:string,id:string,value:EntityRecord) { return (await apiClient.put<EntityRecord>(`${endpoint(route)}/${id}`,value)).data; },
  async remove(route:string,id:string) { await apiClient.delete(`${endpoint(route)}/${id}`); },
  async options(route:string) { return apiClient.options(endpoint(route)); },
  async exists(route:string,id:string) { return (await apiClient.head(`${endpoint(route)}/${id}`)).status === 200; },
};
export const workflowService = {
  dashboard: async () => (await apiClient.get('api/v1/workflows/dashboard')).data,
  patients: async (params:Record<string,unknown>,signal?:AbortSignal) => (await apiClient.get('api/v1/workflows/stored/patients',{params,signal})).data,
  appointments: async (params:Record<string,unknown>,signal?:AbortSignal) => (await apiClient.get('api/v1/workflows/stored/appointments',{params,signal})).data,
  bookAppointment: async (value:EntityRecord) => (await apiClient.post('api/v1/workflows/appointments',value)).data,
  availableBeds: async (wardId?:string) => (await apiClient.get('api/v1/workflows/stored/beds/available',{params:{wardId}})).data,
  admit: async (value:EntityRecord) => (await apiClient.post('api/v1/workflows/stored/admissions',value)).data,
  prescribe: async (value:EntityRecord) => (await apiClient.post('api/v1/workflows/stored/prescriptions',value)).data,
  invoiceSearch: async (params:Record<string,unknown>) => (await apiClient.get('api/v1/workflows/stored/invoices',{params})).data,
};
export const fileService = {
  upload: async (file:File, category='attachment', ownerId?:string, onUploadProgress?:(event:AxiosProgressEvent)=>void) => { const data=new FormData();data.append('file',file);data.append('category',category);if(ownerId)data.append('ownerId',ownerId);return (await apiClient.post('api/v1/files',data,{onUploadProgress})).data; },
  download: async (id:string, filename:string) => { const blob=(await apiClient.get(`api/v1/files/${id}`,{responseType:'blob'})).data;const url=URL.createObjectURL(blob);const a=document.createElement('a');a.href=url;a.download=filename;a.click();URL.revokeObjectURL(url); },
  remove: async (id:string) => apiClient.delete(`api/v1/files/${id}`),
};
