<template>
  <!-- ✅ Main content (after permission is granted) -->
  <div v-if="hasPermission" class="link-container">
    <div>
      <span>Update Power BI Link</span>
    </div>
    <div>
      <input type="text" v-model="link" placeholder="Enter BI link" />
      <button @click="submitLink">Submit</button>
    </div>
  </div>

  <!-- 🔐 Credential Modal -->
  <div v-if="!hasPermission" class="modal-overlay">
    <div class="modal">
      <h3>Enter Credentials</h3>
      <input v-model="username" placeholder="Username" />
      <input v-model="password" type="password" />
      <button @click="grantPermission">Submit</button>
      <p v-if="errorMsg" class="error">{{ errorMsg }}</p>
    </div>
  </div>
</template>

<script setup>
import { ref , onMounted} from 'vue';

const username = ref('');
const password = ref('');
const link = ref('');
const hasPermission = ref(false);
const errorMsg = ref('');

const grantPermission = () => {
  if (username.value === 'admin' && password.value === '1') {
    hasPermission.value = true;
    sessionStorage.setItem('hasPermissionforupdate', 'true');
    errorMsg.value = '';
    // Optional: clear credentials
    username.value = '';
    password.value = '';
  } else {
    errorMsg.value = 'Invalid credentials';
  }
};

const submitLink = () => {
  console.log("BI Link Submitted:", link.value);
  alert(`BI Link submitted: ${link.value}`);
  link.value = '';
};
onMounted(() => {
  const savedPermission = sessionStorage.getItem('hasPermissionforupdate');
  hasPermission.value = savedPermission === 'true';
});

</script>

<style scoped>
.modal-overlay {
  top: 0;
  left: 0;
  display: flex;
  align-items: center;
  justify-content: center;
}

.modal {
  background: white;
  padding: 2rem;
  border-radius: 8px;
  width: 300px;
  text-align: center;
}

.error {
  color: red;
  margin-top: 10px;
}

.link-container {
  margin: 20px;
  padding: 20px;
}
</style>
