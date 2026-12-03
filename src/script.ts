import{MainPage, ContactPage, InfoPage, PersonalPage, ReviewPage} from "./types.js"; 
import{getMainPage, getContactPage, getInfoPage, getPersonalPage, getReviewPage} from "./dataservices.js"; 

console.log("Hello from ts"); 
const loadMainPage = async (): Promise<void> => {
    try{
        const page = await getMainPage(); 
        console.log(page); 
    }catch(error){
     console.error(error); 
    }
}
loadMainPage(); 

const loadContactPage = async (): Promise<void> => {
    try{
        const page = await getContactPage(); 
        console.log(page); 
    }catch(error){
     console.error(error); 
    }
}
loadContactPage(); 

const loadInfoPage = async (): Promise<void> => {
    try{
        const page = await getInfoPage(); 
        console.log(page); 
    }catch(error){
     console.error(error); 
    }
}
loadInfoPage(); 

const loadPersonalPage = async (): Promise<void> => {
    try{
        const page = await getPersonalPage(); 
        console.log(page); 
    }catch(error){
     console.error(error); 
    }
}

loadPersonalPage(); 

const loadReviewPage = async (): Promise<void> => {
    try{
        const page = await getReviewPage(); 
        console.log(page); 
    }catch(error){
     console.error(error); 
    }
}
loadReviewPage(); 
