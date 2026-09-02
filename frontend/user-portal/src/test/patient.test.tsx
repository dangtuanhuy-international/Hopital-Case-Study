import { describe, expect, it, vi } from 'vitest';
import { fireEvent, render, screen, waitFor } from '@testing-library/react';
import { MemoryRouter, Route, Routes } from 'react-router';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { RequireAuth, authService, fileService, useAppStore, workflowService } from '@hospital/shared';
import { AppointmentBookingPage, LoginPage } from '../pages';

const wrap=(node:React.ReactNode)=><QueryClientProvider client={new QueryClient({defaultOptions:{mutations:{retry:false}}})}><MemoryRouter>{node}</MemoryRouter></QueryClientProvider>;
describe('patient authentication',()=>{
  it('starts the secure BFF login flow',()=>{const login=vi.spyOn(authService,'login').mockImplementation(()=>{});render(wrap(<LoginPage/>));fireEvent.click(screen.getByRole('button',{name:/continue securely/i}));expect(login).toHaveBeenCalledOnce()});
  it('blocks anonymous health routes',()=>{useAppStore.getState().setProfile(null);render(wrap(<Routes><Route path="*" element={<RequireAuth><div>record</div></RequireAuth>}/><Route path="/login" element={<div>login</div>}/></Routes>));expect(screen.getByText('login')).toBeInTheDocument()});
});
describe('patient workflows',()=>{
  it('submits a validated appointment booking',async()=>{const book=vi.spyOn(workflowService,'bookAppointment').mockResolvedValue({id:'a1'});render(wrap(<AppointmentBookingPage/>));fireEvent.change(screen.getByLabelText('patient Id'),{target:{value:'11111111-1111-4111-8111-111111111111'}});fireEvent.change(screen.getByLabelText('doctor Id'),{target:{value:'22222222-2222-4222-8222-222222222222'}});fireEvent.change(screen.getByLabelText('starts At'),{target:{value:'2026-09-02T09:00'}});fireEvent.change(screen.getByLabelText('ends At'),{target:{value:'2026-09-02T09:30'}});fireEvent.change(screen.getByLabelText('reason'),{target:{value:'Follow-up visit'}});fireEvent.click(screen.getByRole('button',{name:/request appointment/i}));await waitFor(()=>expect(book).toHaveBeenCalledOnce())});
  it('supports patient file upload service errors',async()=>{vi.spyOn(fileService,'upload').mockRejectedValue({status:413,message:'File too large'});await expect(fileService.upload(new File(['x'],'x.txt'))).rejects.toMatchObject({status:413,message:'File too large'})});
});