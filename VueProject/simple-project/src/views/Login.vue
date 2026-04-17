
<template>
    <div>
        <button > Login </button>
    </div> 
</template> 

<script setup >  
import ref from 'vue' ;
import { useRouter } from 'vue-router' ; 

const router = useRouter() ; 
const handleLogin = () => {
router.push('/app') ; 
} ; 
const data   = ref('') ; 

</script>