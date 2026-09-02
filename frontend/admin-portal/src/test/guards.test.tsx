import { describe, expect, it, vi } from 'vitest';
import { fireEvent, render, screen } from '@testing-library/react';
import { MemoryRouter, Route, Routes } from 'react-router';
import { RequireAuth, RequirePermission, RequireRole, authService, useAppStore } from '@hospital/shared';
import { LoginPage } from '../pages';

describe('admin authentication and guards',()=>{
  it('starts IdentityServer login from the admin page',()=>{const login=vi.spyOn(authService,'login').mockImplementation(()=>{});render(<MemoryRouter><LoginPage/></MemoryRouter>);fireEvent.click(screen.getByRole('button',{name:/sign in/i}));expect(login).toHaveBeenCalledOnce()});
  it('redirects anonymous users to login',()=>{useAppStore.getState().setProfile(null);render(<MemoryRouter initialEntries={['/secure']}><Routes><Route path="/secure" element={<RequireAuth><div>secret</div></RequireAuth>}/><Route path="/login" element={<div>login</div>}/></Routes></MemoryRouter>);expect(screen.getByText('login')).toBeInTheDocument()});
  it('enforces role and permission claims',()=>{useAppStore.getState().setProfile({name:'Admin',roles:['HospitalAdmin'],permissions:['patients.write'],claims:[]});render(<MemoryRouter><RequireRole roles={['HospitalAdmin']}><RequirePermission permission="patients.write"><div>allowed</div></RequirePermission></RequireRole></MemoryRouter>);expect(screen.getByText('allowed')).toBeInTheDocument()});
});