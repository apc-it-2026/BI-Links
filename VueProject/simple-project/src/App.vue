 <template>
  <div>
    
  </div>

  <div>
    <nav class="navbar">
      <span class="title">Apache India BI Dashboards</span> 
      <button @click="OpenLInks"> Add LInks </button> 
      <button @click="OpenDashboard"> Dashobard </button> 
      <button @click="UpdateLinks"> Update Links </button> 
    </nav>
  </div>

  <router-view />  

</template> 

<script setup lang="ts">
import { useRouter } from 'vue-router';  
import {ref} from 'vue' ; 
import Login from '@/views/Login' ; 

const router = useRouter() ; 

const OpenLInks = () => {
router.push('/link') ; 
}
const OpenDashboard = () => {
  router.push('/app') ; 
}
const UpdateLinks = () => {
  router.push('/update') ; 
}
</script>


<style scoped>
.navbar {
  background: #1a2b50;
  color: white;
  padding: 15px 30px;
  display: flex;
  justify-content: space-between;
  align-items: center;
}
.title {
  font-weight: bold;
  font-size: 18px;
}
</style>
