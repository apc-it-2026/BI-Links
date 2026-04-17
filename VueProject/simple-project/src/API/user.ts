import { scmpost } from '@/API/scmapi';
import defaultSettings from '@/config/settings.json';
 
export interface LoginData {
  username: string;
  password: string;
}

export interface LoginRes {
  token: string;
}

export interface ResultParameter {
  code: number;
  msg: string;
  data?: {
    token?: string;
    [key: string]: any;
  };
}

export function login(data: LoginData): ResultParameter {
  return scmpost('SJ_SYSAPI', 'SJ_SYSAPI.User', 'Login', { 
    CompanyCode: defaultSettings.CompanyCode , 
    CompanyName: defaultSettings.CompanyName , 
    UserCode: data.username , 
    UserPassword: data.password , 
  }) as unknown as ResultParameter ; 
} 

export function logout() { 
  return {
    data: null,
    status: 'ok',
    msg: '请求成功',
    code: 200,
  };
} 

 
 
