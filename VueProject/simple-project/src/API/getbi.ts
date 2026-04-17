import axios from "axios";
import url from '@/config/Swaggerlink.json' ;  

export function GetBILinksData() {
  return axios.get("http://localhost:5188/WeatherForecast/bilinks")
    .then(response => {
      console.log(response.data);
      return response.data; // return data if needed
    })
    .catch(error => {
      // return error.data ; 
      console.error("Error fetching BI Links:", error);
    });
}; 



export function GetPermisionStatus(params: { user: string, password: string }) { 
  return axios.get("http://localhost:5188/WeatherForecast/GetPermisionStatus", {
    params: {
      user: params.user,
      password: params.password
    }
  })
    .then(response => {
      return response.data;
    })
    .catch(error => {
      return error.response?.data || error.message;
    });
};

export function AddBILinks(params:any) {
  debugger;
  return axios.post("http://localhost:5188/WeatherForecast/AddBILinks", {
      name: params.name,
      color: params.color,
      borderColor: params.bordercolor,   
      url: params.link,
      visible: params.visible
  }).then(response => {
    return response.data;
  }).catch(error => {
    return error.response?.data || error.message;
  });
} 


 




