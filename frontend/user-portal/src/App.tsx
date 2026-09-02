import { useMemo } from 'react';
import { CssBaseline, ThemeProvider } from '@mui/material';
import { BrowserRouter, Route, Routes } from 'react-router';
import { NotificationHost, RequireRole, RequireSession, createHospitalTheme, useAppStore } from '@hospital/shared';
import { PatientLayout } from './app/PatientLayout';
import { AppointmentBookingPage, DashboardPage, FilesPage, LoginPage, ProfilePage, ResourceRoutePage, StatusPage } from './pages';

export default function App() {
  const mode = useAppStore(s => s.mode);
  const theme = useMemo(() => createHospitalTheme(mode), [mode]);
  return <ThemeProvider theme={theme}><CssBaseline/><BrowserRouter><Routes>
    <Route path="/login" element={<LoginPage/>}/>
    <Route element={<RequireSession><RequireRole roles={['User','Patient']}><PatientLayout/></RequireRole></RequireSession>}>
      <Route index element={<DashboardPage/>}/><Route path="appointments/book" element={<AppointmentBookingPage/>}/><Route path="health/:route" element={<ResourceRoutePage/>}/><Route path="files" element={<FilesPage/>}/><Route path="profile" element={<ProfilePage/>}/>
    </Route>
    <Route path="/403" element={<StatusPage code={403}/>}/><Route path="*" element={<StatusPage code={404}/>}/>
  </Routes></BrowserRouter><NotificationHost/></ThemeProvider>;
}
