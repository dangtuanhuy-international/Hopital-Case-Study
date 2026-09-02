import { describe, expect, it, vi } from 'vitest';
import { AxiosError, AxiosHeaders, type AxiosResponse, type InternalAxiosRequestConfig } from 'axios';
import { apiClient, authService } from '@hospital/shared';
const response=(config:InternalAxiosRequestConfig,status=200,data:unknown={}):AxiosResponse=>({config,status,data,statusText:String(status),headers:new AxiosHeaders()});
describe('patient HTTP resilience',()=>{
  it('normalizes network and timeout failures',async()=>{const adapter=async(config:InternalAxiosRequestConfig)=>{throw new AxiosError('timeout','ECONNABORTED',config)};await expect(apiClient.get('/slow',{adapter})).rejects.toMatchObject({message:'The request timed out.'})});
  it('runs a single refresh for concurrent unauthorized requests',async()=>{let calls=0;const refresh=vi.spyOn(authService,'refresh').mockResolvedValue();const adapter=async(config:InternalAxiosRequestConfig)=>{calls++;if(calls<=2)throw new AxiosError('unauthorized','ERR',config,undefined,response(config,401));return response(config)};await Promise.all([apiClient.get('/a',{adapter}),apiClient.get('/b',{adapter})]);expect(refresh).toHaveBeenCalledTimes(1)});
});