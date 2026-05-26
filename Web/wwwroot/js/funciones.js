
window.downloadFileFromStream = async (filename, contentRefencie) => {
    const arrayBuffer = await contentRefencie.arrayBuffer();
    const blob = new Blob([arrayBuffer], { type: 'text/csv' });
    const url = URL.createObjectURL(blob);
    const anchorElement = document.createElement('a');
    anchorElement.href = url;
    anchorElement.download = filename ?? '';
    anchorElement.click();
    anchorElement.remove();
    URL.revokeObjectURL(url);
};
