import{MainPage} from "./types.js"; 
import{getMainPage} from "./dataservices.js"; 

console.log("Hello From Main Page");


const mainHead1 = document.getElementById("mainHead1") as HTMLHeadElement;

const img_name1 = document.getElementById("img1_name") as HTMLHeadElement;

const support1 = document.getElementById("support1") as HTMLParagraphElement;

const img_name2 = document.getElementById("img2_name") as HTMLHeadElement;

const support2 = document.getElementById("support2") as HTMLParagraphElement;

const road = document.getElementById("road") as HTMLParagraphElement;

const roadsupport = document.getElementById("roadSupport") as HTMLParagraphElement;

const mainButton = document.getElementById("main-button") as HTMLButtonElement;

const navLinks = document.getElementById("nav-links");

const hamburgetButton = document.getElementById("hamburger"); 

hamburgetButton?.addEventListener("click", toggleMenu); 
let hidden = false; 
function toggleMenu(){
    
    navLinks?.classList.toggle('block');
    navLinks?.classList.toggle('flex'); 
    
    
   
}

const createMain = (main: MainPage):void => {
    
    const title = document.createElement("h1");
    title.textContent = main.header.slice(0, main.header.length /2 - 1);

    const title2 = document.createElement("h1");
    title2.textContent = main.header.slice(main.header.length /2 - 1);
    title2.className = "text-yellow-300 mt-3";

    const img1_name1 = document.createElement("h2");
    img1_name1.textContent = main.supportTitleOne;

    const supportone = document.createElement("p");
    supportone.textContent = main.supportTextOne;

    const img2_name2 = document.createElement("h2");
    img2_name2.textContent = main.supportTitleTwo;

    const supporttwo = document.createElement("p");
    support2.textContent = main.supportTextTwo;

    const road1 = document.createElement("p");
    road1.textContent = main.callHeader + "?";

    const roadSupport1 = document.createElement("p");
    roadSupport1.textContent = main.callText;

    const buttonText1 = document.createElement("button");
    buttonText1.textContent = main.buttonText + "!";


    mainHead1.appendChild(title);
    mainHead1.appendChild(title2);
    support1.appendChild(supportone);
    img_name1.appendChild(img1_name1);
    img_name2.appendChild(img2_name2);
    support2.appendChild(supporttwo);
    road.appendChild(road1);
    roadsupport.appendChild(roadSupport1);
    mainButton.appendChild(buttonText1);


}

const loadMainPage = async (): Promise<void> => {
    try{
        const page = await getMainPage(); 
        
        createMain(page[1]);
        
        console.log(page); 
    }catch(error){
     console.error(error); 
    }
}
loadMainPage();