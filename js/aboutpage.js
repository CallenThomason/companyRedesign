import { getPersonalPage } from "./dataservices.js";
console.log("Hello From About Page");
const aboutTitle = document.getElementById("about-title");
const mission = document.getElementById("mission");
const missionText = document.getElementById("mission-text");
const founder = document.getElementById("founder");
const greeting = document.getElementById("greeting");
const greetingText = document.getElementById("greeting-text");
const aboutButton = document.getElementById("about-button");
const createAbout = (about) => {
    const title = document.createElement("h1");
    title.textContent = about.header;
    const mission1 = document.createElement("h2");
    mission1.textContent = about.header2;
    const mission_text = document.createElement("p");
    mission_text.textContent = about.header2_tag;
    const founderText = document.createElement("p");
    founderText.textContent = about.name;
    const greetingTitle = document.createElement("h2");
    greetingTitle.textContent = about.header3;
    const greetingText1 = document.createElement("p");
    greetingText1.textContent = about.header3_tag;
    const aboutButtonText = document.createElement("button");
    aboutButtonText.textContent = about.button_txt;
    aboutTitle.appendChild(title);
    mission.appendChild(mission1);
    missionText.appendChild(mission_text);
    founder.appendChild(founderText);
    greeting.appendChild(greetingTitle);
    greetingText.appendChild(greetingText1);
    aboutButton.appendChild(aboutButtonText);
};
const loadPersonalPage = async () => {
    try {
        const page = await getPersonalPage();
        createAbout(page[1]);
        console.log(page);
    }
    catch (error) {
        console.error(error);
    }
};
loadPersonalPage();
