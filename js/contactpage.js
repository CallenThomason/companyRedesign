import { getContactPage } from "./dataservices.js";
const header = document.getElementById("header");
const contactPage = (contact) => {
    const headText = document.createElement("h1");
    headText.textContent = contact.header;
    headText.className = "text-yellow-300 font-bold text-5xl";
    const headMessage = document.createElement("p");
    headMessage.textContent = contact.tagline1;
    header.appendChild(headText);
    header.appendChild(headMessage);
};
const loadContactPage = async () => {
    try {
        const page = await getContactPage();
        console.log(page[2]);
        contactPage(page[2]);
    }
    catch (error) {
        console.error(error);
    }
};
loadContactPage();
