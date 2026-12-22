window.openPdfDocument = async function (streamReference) {
    const arrayBuffer = await streamReference.arrayBuffer();

    const blob = new Blob(
        [arrayBuffer],
        { type: "application/pdf" }
    );

    const url = URL.createObjectURL(blob);

    window.open(url, "_blank");

    setTimeout(() => URL.revokeObjectURL(url), 60000);
};