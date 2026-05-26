function descargarArchivo(base64Data, fileName) {
    const link = document.createElement('a');
    link.download = fileName;
    link.href = 'data:application/pdf;base64,' + base64Data;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
}


function abrirReporteEnNuevaPagina(base64Pdf) {
    const pdfWindow = window.open("");
    pdfWindow.document.write(
        `<iframe width="100%" height="100%" src="data:application/pdf;base64,${base64Pdf}"></iframe>`
    );
}