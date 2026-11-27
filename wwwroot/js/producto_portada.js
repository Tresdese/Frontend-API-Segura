const archivo = document.getElementById("ArchivoId");
const vista = document.getElementById("vistaPortada");
function actualizar() {
    if (!archivo || !vista) return;
    vista.hidden = !archivo.value;
    if (archivo.value) vista.src = `${vista.dataset.base}/api/archivos/${encodeURIComponent(archivo.value)}`;
}
archivo?.addEventListener("change", actualizar);
actualizar();
