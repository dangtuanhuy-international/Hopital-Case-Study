import { beforeEach, describe, expect, it, vi } from 'vitest';
import { AxiosError, AxiosHeaders, type AxiosResponse, type InternalAxiosRequestConfig } from 'axios';
import { apiClient, authService, fileService, resourceService } from '@hospital/shared';

const response=(config:InternalAxiosRequestConfig,status=200,data:unknown={}):AxiosResponse=>({config,status,data,statusText:String(status),headers:new AxiosHeaders()});
beforeEach(()=>vi.restoreAllMocks());

describe('central HTTP client',()=>{
  it('adds correlation and accept headers in the request interceptor',async()=>{let seen:InternalAxiosRequestConfig|undefined;await apiClient.get('/probe',{adapter:async config=>{seen=config;return response(config)}});expect(seen?.headers.get('X-Correlation-ID')).toMatch(/[a-f0-9-]{16,}/i);expect(seen?.headers.get('Accept')).toBe('application/json')});
  it('normalizes validation responses',async()=>{const adapter=async(config:InternalAxiosRequestConfig)=>{throw new AxiosError('bad','ERR_BAD_RESPONSE',config,undefined,response(config,422,{title:'Validation failed',errors:{name:['Required']},correlationId:'corr-1'}))};await expect(apiClient.get('/bad',{adapter})).rejects.toMatchObject({status:422,message:'Validation failed',validationErrors:{name:['Required']},correlationId:'corr-1'})});
  it('locks concurrent 401 refresh and retries every waiting request',async()=>{let calls=0;const refresh=vi.spyOn(authService,'refresh').mockImplementation(async()=>{await Promise.resolve()});const adapter=async(config:InternalAxiosRequestConfig)=>{calls++;if(calls<=2)throw new AxiosError('unauthorized','ERR_BAD_RESPONSE',config,undefined,response(config,401));return response(config,200,{ok:true})};const result=await Promise.all([apiClient.get('/one',{adapter}),apiClient.get('/two',{adapter})]);expect(refresh).toHaveBeenCalledTimes(1);expect(result.every(x=>x.status===200)).toBe(true)});
});

describe('domain services',()=>{
  it('uses the centralized client for patient CRUD',async()=>{const post=vi.spyOn(apiClient,'post').mockResolvedValue({data:{id:'p1'}} as any);await resourceService.create('patients',{firstName:'Ada'});expect(post).toHaveBeenCalledWith('api/v1/patients',{firstName:'Ada'})});
  it('uploads multipart files without manually setting a boundary',async()=>{const post=vi.spyOn(apiClient,'post').mockResolvedValue({data:{id:'f1'}} as any);const file=new File(['record'],'record.txt',{type:'text/plain'});await fileService.upload(file);const [,body,config]=post.mock.calls[0];expect(body).toBeInstanceOf(FormData);expect(config?.headers).toBeUndefined()});
});