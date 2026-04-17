import { scmpost , ResultParameter } from "./scmapi";

export interface policyListRes {
  list: any[];
}

export async function GetBILinks() {  
  debugger ; 
  const result: policyListRes = { list: [] };
  const data: ResultParameter = await scmpost( 
    'KZ_E2EAPI',
    'KZ_E2EAPI.Controllers.BusinessController', 
    'GetBILinks',  
    {} 
  );
  if (!data.IsSuccess) {
    throw new Error(data.ErrMsg);
  } else {
    if (data.RetData !== '') {
      result.list = JSON.parse(data.RetData) as any[];
    }
    return result;
  }
}  