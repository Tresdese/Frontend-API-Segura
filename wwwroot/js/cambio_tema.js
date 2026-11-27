const tema = localStorage.getItem("tema") || "light";
document.documentElement.setAttribute("data-bs-theme", tema);
document.getElementById("tema")?.addEventListener("click", () => {
    const actual = document.documentElement.getAttribute("data-bs-theme");
    const siguiente = actual === "dark" ? "light" : "dark";
    document.documentElement.setAttribute("data-bs-theme", siguiente);
    localStorage.setItem("tema", siguiente);
});
