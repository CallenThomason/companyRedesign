import{MainPage, ContactPage, InfoPage, PersonalPage, ReviewPage} from "./types.js"; 
import{getMainPage, getContactPage, getInfoPage, getPersonalPage, getReviewPage} from "./dataservices.js"; 

console.log("Hello from the ReviewPage");

const result = document.getElementById("review-result") as HTMLUListElement; 
const page = document.getElementById("page"); 

const createCard = (review: ReviewPage):HTMLElement =>{
    
    const card = document.createElement("li"); 
    card.className = "grid grid-cols-2 bg-white border-2 rounded-xl p-2 w-auto max-w-200 "

    const name = document.createElement("h2"); 
    name.textContent = review.name; 
    name.className = "font-bold mx-auto my-auto text-xl lg:text-3xl"

    const stars = document.createElement("img"); 
    stars.src = "../assets/stars.png"; 
    stars.alt = "5-stars"; 

    const paragraph = document.createElement("p"); 
    paragraph.textContent = review.review; 
    paragraph.className = "col-span-2 text-base lg:text-md"

    card.appendChild(name);
    card.appendChild(stars); 
    card.appendChild(paragraph); 
    console.log(card); 
    return card; 

}

const showReview = (reviewList: ReviewPage[]): void => {
 
    reviewList.forEach((review: ReviewPage) =>  {
        
        result.appendChild(createCard(review)); 
    })
   // page.appendChild(result); 
    console.log(result); 
}


const loadReviewPage = async (): Promise<void> => {
    try{
        const page = await getReviewPage(); 
        console.log(page); 
        showReview(page); 
    }catch(error){
     console.error(error); 
    }
}

loadReviewPage(); 