import axios from 'axios';
import { runtimeConfig } from './config';
import { useAppStore } from './store';
import type { AuthProfile } from './types';

const bff = axios.create({ baseURL: runtimeConfig.bffBaseUrl, withCredentials: true, timeout: 30000 });
let csrfToken: string | undefined;
export const authService = {
  login(returnUrl = new URL('/', window.location.href).href) { window.location.assign(`${runtimeConfig.bffBaseUrl}/bff/login?returnUrl=${encodeURIComponent(returnUrl)}`); },
  async profile(): Promise<AuthProfile> { const { data } = await bff.get('/bff/profile'); const claims = data.claims ?? []; const values = (names:string[]) => claims.filter((x:{type:string}) => names.includes(x.type)).map((x:{value:string}) => x.value); const profile = { name: data.name, claims, roles: values(['role','http://schemas.microsoft.com/ws/2008/06/identity/claims/role']), permissions: values(['permission']) }; useAppStore.getState().setProfile(profile); return profile; },
  async csrf() { if (!csrfToken) csrfToken = (await bff.get('/bff/csrf')).data.token; return csrfToken; },
  async refresh() { const token = await this.csrf(); await bff.post('/bff/refresh', undefined, { headers: { 'X-CSRF-TOKEN': token } }); },
  async logout() { const token = await this.csrf(); await bff.post('/bff/logout', undefined, { headers: { 'X-CSRF-TOKEN': token } }); useAppStore.getState().setProfile(null); window.location.assign('/'); },
  clear() { csrfToken = undefined; useAppStore.getState().setProfile(null); },
};
