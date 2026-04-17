import { createRouter, createWebHistory } from 'vue-router';
import BI_Dashboards from '@/views/BI_Dashboards.vue';
import AddBILink from '@/views/AddBILink.vue';
import UpdateLinks from '@/views/UpdateLinks.vue';

const routes = [
  {
    path : '/' , 
    redirect : '/app'
  } , 
  {
    path: '/app',
    name: 'Dashboard',
    component: BI_Dashboards,
    meta: { requiresAuth: true }, 
  },
  {
    path : '/link' , 
    name : 'LInks' , 
    component : AddBILink , 
  //  meta : {requiresAuth : true } , 
  } , 
  {
    path : '/update' , 
    name : 'UpdateLinks' , 
    component : UpdateLinks
  }

];

const router = createRouter({
  history: createWebHistory(),
  routes,
});

 

export default router;  
