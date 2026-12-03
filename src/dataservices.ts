import{MainPage, ContactPage, InfoPage, PersonalPage, ReviewPage} from "./types.js"; 

const baseUrl = " http://localhost:5212"

export const getMainPage = async (): Promise<MainPage[]> => {
    const response = await fetch(`${baseUrl}/api/main`);
    if(!response.ok){
        throw new Error("Request failed: " + response.status);
    }
    const data: MainPage[] = await response.json(); 
    return data; 
}

export const getContactPage = async(): Promise<ContactPage[]> => {
     const response = await fetch(`${baseUrl}/api/contact`);
    if(!response.ok){
        throw new Error("Request failed: " + response.status);
    }
    const data: ContactPage[] = await response.json(); 
    return data; 
}

export const getInfoPage = async(): Promise<InfoPage[]> => {
     const response = await fetch(`${baseUrl}/api/info`);
    if(!response.ok){
        throw new Error("Request failed: " + response.status);
    }
    const data: InfoPage[] = await response.json(); 
    return data; 
}

export const getPersonalPage = async(): Promise<PersonalPage[]> =>{
     const response = await fetch(`${baseUrl}/api/personal`);
    if(!response.ok){
        throw new Error("Request failed: " + response.status);
    }
    const data: PersonalPage[] = await response.json(); 
    return data; 
}

export const getReviewPage = async(): Promise<ReviewPage[]> =>{
     const response = await fetch(`${baseUrl}/api/review`);
    if(!response.ok){
        throw new Error("Request failed: " + response.status);
    }
    const data: ReviewPage[] = await response.json(); 
    return data; 
}