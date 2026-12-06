import{MainPage, ContactPage, InfoPage, PersonalPage, ReviewPage} from "./types.js"; 
import{getMainPage, getContactPage, getInfoPage, getPersonalPage, getReviewPage} from "./dataservices.js"; 

const title = document.getElementById("title") as HTMLHeadElement; 

const stepOne = document.getElementById("stepOne") as HTMLHeadElement;
const stepTwo = document.getElementById("stepTwo") as HTMLHeadElement;
const stepThree = document.getElementById("stepThree") as HTMLHeadElement;
const stepFour = document.getElementById("stepFour") as HTMLHeadElement;

const callToAction = document.getElementById("callToAction") as HTMLHeadElement; 
const why = document.getElementById("why") as HTMLHeadElement; 

const img_name1 = document.getElementById("img1_name") as HTMLHeadElement;

const support1 = document.getElementById("support1") as HTMLParagraphElement;

const img_name2 = document.getElementById("img2_name") as HTMLHeadElement;

const support2 = document.getElementById("support2") as HTMLParagraphElement;

const loadPage = (page: InfoPage): void => {
     const header = document.createElement("h1");
    const header2 = document.createElement("h1");
    const line = page.title.slice(0, page.title.length / 2 - 4);
    const line2 = page.title.slice(page.title.length / 2 - 1);
    header.textContent = line;
    header2.textContent = line2;
    header2.className = "text-yellow-300";
    const paragraph = document.createElement("p");
    paragraph.textContent = page.disc;
    paragraph.className = "font-normal text-sm lg:text-lg";

    const first = document.createElement("h2"); 
    
    const firstTitle = document.createElement("h3"); 
    firstTitle.textContent = `1. ${page.stepOne}`; 
    firstTitle.className = "text-2xl md:text-4xl font-semibold px-4 py-2 p-2"; 

    const firstSubText = document.createElement("p"); 
    firstSubText.textContent = page.subTextOne; 
    firstSubText.className = "mx-13"

    first.appendChild(firstTitle);
    first.appendChild(firstSubText); 

     const second = document.createElement("h2"); 
    
    const secondTitle = document.createElement("h3"); 
    secondTitle.textContent = `2. ${page.stepTwo}`; 
    secondTitle.className = "text-2xl md:text-4xl font-semibold px-4 py-2 p-2"; 

    const secondSubText = document.createElement("p"); 
    secondSubText.textContent = page.subTextTwo; 
    secondSubText.className = "mx-13"
    second.appendChild(secondTitle);
    second.appendChild(secondSubText); 

     const third = document.createElement("h2"); 
    
    const thirdTitle = document.createElement("h3"); 
    thirdTitle.textContent = `3. ${page.stepThree}`; 
    thirdTitle.className = "text-2xl md:text-4xl font-semibold px-4 py-2 p-2"; 

    const thirdSubText = document.createElement("p"); 
    thirdSubText.textContent = page.subTextThree; 
    thirdSubText.className = "mx-13"
    third.appendChild(thirdTitle);
    third.appendChild(thirdSubText); 

     const fourth = document.createElement("h2"); 
    
    const fourthTitle = document.createElement("h3"); 
    fourthTitle.textContent = `4. ${page.stepFour}`; 
    fourthTitle.className = "text-2xl md:text-4xl font-semibold px-4 py-2 p-2"; 

    const fourthSubText = document.createElement("p"); 
    fourthSubText.textContent = page.subTextFour; 
    fourthSubText.className = "mx-13"
    fourth.appendChild(fourthTitle);
    fourth.appendChild(fourthSubText); 

    const whyText = document.createElement("p"); 
    whyText.textContent = page.choice; 
    whyText.className = "font-normal text-base lg:text-xl mx-auto max-w-150 pb-12"; 


    


    title.appendChild(header);
    title.appendChild(header2);
    title.appendChild(paragraph);
   
    stepOne.appendChild(first); 
    stepTwo.appendChild(second); 
    stepThree.appendChild(third); 
    stepFour.appendChild(fourth); 

    why.appendChild(whyText); 
   
    


}
const createMain = (main: MainPage): void => {
 const img1_name1 = document.createElement("h2");
    img1_name1.textContent = main.supportTitleOne;

    const supportone = document.createElement("p");
    supportone.textContent = main.supportTextOne;

    const img2_name2 = document.createElement("h2");
    img2_name2.textContent = main.supportTitleTwo;

    const supporttwo = document.createElement("p");
    support2.textContent = main.supportTextTwo;

     support1.appendChild(supportone);
    img_name1.appendChild(img1_name1);
    img_name2.appendChild(img2_name2);
    support2.appendChild(supporttwo);
}
    
    const loadMainPage = async (): Promise<void> => {
        try{
            const page = await getMainPage(); 
            
            createMain(page[1]);
            
            
        }catch(error){
         console.error(error); 
        }
    }
    loadMainPage();


const loadInfoPage = async (): Promise<void> => {
    try{
        const page: InfoPage[] = await getInfoPage(); 
        loadPage(page[0]); 
    }catch(error){
     console.error(error); 
    }
}
loadInfoPage(); 