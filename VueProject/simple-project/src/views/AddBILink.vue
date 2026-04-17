<template>
  <div v-if="GettinghasPermission" class="link-container">
    <div>
      <div>
        <span>Add Power BI Link</span>
      </div>
      <div>
        <span>
          Name 
        </span>
        <input type="text" v-model="formodel.name" placeholder="Enter BI Name" /> 
      </div>
      <div>
        <span>
          Color 
        </span>
        <input type="text" v-model="formodel.color" placeholder="Enter BI Color" /> 
      </div>
      <div>
        <span>
          Border Color 
        </span>
        <input type="text" v-model="formodel.bordercolor" placeholder="Enter BI Border Color" /> 
      </div>
      <div>
        <span>
          Url 
        </span>
        <input type="text" v-model="formodel.link" placeholder="Enter BI Url" /> 
      </div>
      <div>
        <span>
          Visible 
        </span>
        <input type="text" v-model="formodel.visible" placeholder="Enter BI Visible or not" /> 
      </div>
      <div>
        <button @click="submitLink" class="LInk-submit">Submit</button>
      </div>
      <div>
        <p style="color: green;"> {{ AddreturnMsg.value }}</p> 
      </div>
    </div>
  </div>

  <div v-if="!hasPermission" class="modal-overlay">
    <div class="modal">
      <h3>Enter Credentials</h3>
      <div>
        <input v-model="username" placeholder="Username" />
      </div>
      <div>
        <input v-model="password" type="password" placeholder="password" />
      </div>
      <div>
        <button @click="grantPermission" class="submitbutton">Submit</button>
      </div>
      <div>
        <p v-if="errorMsg" class="error">{{ errorMsg }}</p>
      </div>
    </div>
  </div>



</template>

<script setup>
import { ref, onMounted } from 'vue';
import { GetPermisionStatus , AddBILinks } from '@/API/getbi'; 

const username = ref('');
const password = ref('');
const GeneralModel = () => {
      return {
        link : '' , 
        name : '' , 
        color : '' , 
        bordercolor : '' , 
        visible : ''
      }
  }
const formodel = ref(GeneralModel()) ; 
const hasPermission = ref(false);
const GettinghasPermission = ref(false);
const errorMsg = ref('');
const AddreturnMsg = ref('') ;  
const grantPermission = async () => {
  debugger;
  const data = await GetPermisionStatus({ user: username.value, password: password.value });
  console.log(data);
  if (data === true) {
    hasPermission.value = true;
    GettinghasPermission.value = true;
    sessionStorage.setItem('hasPermissionforaddlink', 'true');  
    errorMsg.value = '';
    username.value = '';
    password.value = '';
  }
  else {
    errorMsg.value = 'Invalid credentials';
  }
};

const submitLink = async() => {
  debugger; 
  const data = await AddBILinks(formodel.value) ; 
  console.log(data) ; 
  AddreturnMsg.value = data ; 
  
};

onMounted(() => {
  const savedPermission = sessionStorage.getItem('hasPermissionforaddlink');
  hasPermission.value = savedPermission === 'true';
  GettinghasPermission.value = savedPermission === 'true';
});
</script>

<style scoped>
.modal-overlay {
  /* position: fixed; */
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  display: flex;
  justify-content: center;
  align-items: center;
  z-index: 999;
}

.modal {
  background: white;
  padding: 2rem;
  border-radius: 10px;
  width: 300px;
  box-shadow: 0 0 10px rgba(0, 0, 0, 0.25);
  text-align: center;
  margin: 10px;

}

.error {
  color: red;
  margin-top: 10px;
}

input {
  margin: 10px;
  padding: 10px;
  border-radius: 5px;

}

.submitbutton {
  padding: 10px 20px 10px 20px;
  margin-top: 10px;
  background-color: rgb(243, 211, 130);
  color: rgb(75, 7, 7);
  font-weight: bold;
  border-radius: 5px;
  border: 2px solid black;
  cursor: pointer;
  font-size: 16px;
}
.LInk-submit {
    padding: 10px 20px 10px 20px;
  margin-top: 10px;
  background-color: rgb(243, 211, 130);
  color: rgb(75, 7, 7);
  font-weight: bold;
  border-radius: 5px;
  border: 2px solid black;
  cursor: pointer;
  font-size: 16px;
}
.link-container {
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  display: flex;
  justify-content: center;
  align-items: center;
  z-index: 999;
}
</style>
