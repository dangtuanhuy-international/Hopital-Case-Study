import { create } from 'zustand';
import type { PaletteMode } from '@mui/material';
import type { AuthProfile } from './types';

type Severity = 'success'|'info'|'warning'|'error';
interface AppState { mode: PaletteMode; profile: AuthProfile | null; notification?: { message: string; severity: Severity }; toggleMode(): void; setProfile(profile: AuthProfile|null): void; notify(message: string, severity?: Severity): void; clearNotification(): void }
export const useAppStore = create<AppState>((set) => ({ mode: 'light', profile: null, toggleMode: () => set(s => ({ mode: s.mode === 'light' ? 'dark' : 'light' })), setProfile: profile => set({ profile }), notify: (message, severity='info') => set({ notification: { message, severity } }), clearNotification: () => set({ notification: undefined }) }));
