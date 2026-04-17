<script setup>
import { onMounted, ref } from 'vue';
import {GetBILinksData} from '@/API/getbi';


const dashboards = ref();

const GetBILinksMethod = async () => {
  debugger;
  const data = await GetBILinksData();
  console.log(data);
  dashboards.value = data;
};

const Openlink = (url) => {  
window.open(url, "_blank"); 
} ; 

onMounted(async () => {
  await GetBILinksMethod(); 
});

function openDashboard(index) {
  dashboards.value[index].visible = !dashboards.value[index].visible;
} 


</script>

<template>
  <div class="container">

    <div class="card" v-for="(item, index) in dashboards" :key="index"
      :style="{ backgroundColor: item.color, borderLeft: '5px solid ' + item.borderColor }">
      <div class="content">
        <img src="https://img.icons8.com/color/48/000000/power-bi.png" alt="Power BI" />
        <span>{{ item.name }}</span>
        <div class="buttons-div">
          <button @click="openDashboard(index)">
            {{ item.visible ? 'Close' : 'Open' }}
          </button>
          <button @click="Openlink(item.url)"> Link </button>  
        </div>


      </div>

      <div v-if="item.visible" class="iframe-container">
        <iframe :src="item.url" frameborder="0" allowfullscreen></iframe>
      </div>

    </div>
  </div>
</template>


<style scoped>
.container {
  max-width: 100%;
  margin: 0 auto;
  padding: 40px 20px;
  font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
  background-color: #f4f7fa;
  height: 100%;
}

h2 {
  text-align: center;
  margin-bottom: 30px;
  color: #1a2b50;
  font-size: 28px;
  font-weight: 700;
}

.card {
  border-radius: 14px;
  padding: 20px 25px;
  margin-bottom: 25px;
  box-shadow: 0 6px 14px rgba(0, 0, 0, 0.05);
  transition: transform 0.2s ease, box-shadow 0.2s ease;
}

.card:hover {
  transform: translateY(-3px);
  box-shadow: 0 12px 24px rgba(0, 0, 0, 0.08);
}

.content {
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.content img {
  height: 36px;
  margin-right: 16px;
}

.content span {
  flex: 1;
  font-size: 17px;
  font-weight: 600;
  color: #1e1e2f;
  margin-left: 10px;
}

button {
  background-color: #2563eb;
  color: white;
  padding: 8px 18px;
  font-size: 14px;
  font-weight: 600;
  border: none;
  border-radius: 8px;
  cursor: pointer;
  transition: background-color 0.3s ease, transform 0.2s ease;
  box-shadow: 0 4px 10px rgba(37, 99, 235, 0.2);
}

button:hover {
  background-color: #1e40af;
  transform: scale(1.05);
}

.iframe-container {
  margin-top: 15px;
  overflow: hidden;
  border-radius: 10px;
  transition: all 0.3s ease-in-out;
  border: 1px solid #ccc;
  background-color: white;
}

iframe {
  width: 100%;
  height: 420px;
  border: none;
  border-radius: 8px;
}
.buttons-div {
  display: flex;
  gap: 10px;
  flex-wrap: wrap;
}

</style>
