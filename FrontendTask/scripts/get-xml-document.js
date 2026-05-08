async function getXmlDocument(xmlUrl) {
    let parser = new DOMParser(),
        response = await fetch(xmlUrl),
        xmlText = await response.text(),
        xmlDocument = parser.parseFromString(xmlText, 'text/xml');

    return xmlDocument;
}
