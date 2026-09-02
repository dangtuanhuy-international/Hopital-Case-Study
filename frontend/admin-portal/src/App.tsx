import { useMemo } from 'react';
import { CssBaseline, ThemeProvider } from '@mui/material';
import { BrowserRouter, Route, Routes } from 'react-router';
import { NotificationHost, RequireRole, RequireSession, createHospitalTheme, useAppStore } from '@hospital/shared';
import { AdminLayout } from './app/AdminLayout';
import { DashboardPage, FilesPage, LoginPage, ResourceRoutePage, StatusPage, UsersPage } from './pages';

export default function App() {
  const mode = useAppStore(s => s.mode);
  const theme = useMemo(() => createHospitalTheme(mode), [mode]);
  return <ThemeProvider theme={theme}><CssBaseline/><BrowserRouter><Routes>
    <Route path="/login" element={<LoginPage/>}/>
    <Route element={<RequireSession><RequireRole roles={['Admin','HospitalAdmin','SuperAdmin']}><AdminLayout/></RequireRole></RequireSession>}>
      <Route index element={<DashboardPage/>}/><Route path="resources/:route" element={<ResourceRoutePage/>}/><Route path="identity/users" element={<UsersPage/>}/><Route path="files" element={<FilesPage/>}/>
    </Route>
    <Route path="/403" element={<StatusPage code={403}/>}/><Route path="/500" element={<StatusPage code={500}/>}/><Route path="*" element={<StatusPage code={404}/>}/>
  </Routes></BrowserRouter><NotificationHost/></ThemeProvider>;
}
