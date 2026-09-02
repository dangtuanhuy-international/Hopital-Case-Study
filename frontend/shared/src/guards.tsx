import { useEffect, useState, type PropsWithChildren, type ReactNode } from 'react';
import { Navigate, useLocation } from 'react-router';
import { authService } from './auth';
import { useAppStore } from './store';
import { LoadingPage } from './components';

export function RequireSession({children}:{children:ReactNode}) { const [ready,setReady]=useState(false);useEffect(()=>{authService.profile().catch(()=>authService.clear()).finally(()=>setReady(true))},[]);return ready?<RequireAuth>{children}</RequireAuth>:<LoadingPage/>; }

export function RequireAuth({children}:{children:ReactNode}) { const profile=useAppStore(s=>s.profile);const location=useLocation();return profile ? children : <Navigate to="/login" state={{from:location.pathname}} replace/>; }
export function RequireRole({roles,children}:{roles:string[],children:ReactNode}) { const current=useAppStore(s=>s.profile?.roles??[]);return roles.some(x=>current.includes(x))?children:<Navigate to="/403" replace/>; }
export function RequirePermission({permission,children}:PropsWithChildren<{permission:string}>) { const current=useAppStore(s=>s.profile?.permissions??[]);return current.includes(permission)?children:<Navigate to="/403" replace/>; }
