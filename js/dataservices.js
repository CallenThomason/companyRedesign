const baseUrl = " http://localhost:5212";
export const getMainPage = async () => {
    const response = await fetch(`${baseUrl}/api/main`);
    if (!response.ok) {
        throw new Error("Request failed: " + response.status);
    }
    const data = await response.json();
    return data;
};
export const getContactPage = async () => {
    const response = await fetch(`${baseUrl}/api/contact`);
    if (!response.ok) {
        throw new Error("Request failed: " + response.status);
    }
    const data = await response.json();
    return data;
};
export const getInfoPage = async () => {
    const response = await fetch(`${baseUrl}/api/info`);
    if (!response.ok) {
        throw new Error("Request failed: " + response.status);
    }
    const data = await response.json();
    return data;
};
export const getPersonalPage = async () => {
    const response = await fetch(`${baseUrl}/api/personal`);
    if (!response.ok) {
        throw new Error("Request failed: " + response.status);
    }
    const data = await response.json();
    return data;
};
export const getReviewPage = async () => {
    const response = await fetch(`${baseUrl}/api/review`);
    if (!response.ok) {
        throw new Error("Request failed: " + response.status);
    }
    const data = await response.json();
    return data;
};
