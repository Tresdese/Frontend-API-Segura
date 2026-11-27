const archivo = document.getElementById("Portada");
const vista = document.getElementById("vistaPortada");
let url;
archivo?.addEventListener("change", () => {
    if (url) URL.revokeObjectURL(url);
    const file = archivo.files[0];
    if (!file) { vista.hidden = true; return; }
    url = URL.createObjectURL(file);
    vista.src = url;
    vista.hidden = false;
});
