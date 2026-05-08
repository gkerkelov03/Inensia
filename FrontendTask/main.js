ParseXmlIntoTable();

async function ParseXmlIntoTable() {
    let xmlDocument = await getXmlDocument('https://test.ce2s.net/Study.xml'),
        tableColumns = ['Alias', 'Field', 'Value'],
        tableRows = [],
        xPathExpressions = [
            generateXPathExpression('Item', 'alias', 'sys_System', 'name'),
            generateXPathExpression(
                'Item',
                'alias',
                'sm_Study',
                'name',
                'state'
            ),
            generateXPathExpression('Item', 'alias', 'sm_Task', 'keyed-name'),

            generateXPathExpression(
                'Item',
                'alias',
                're_Requirement',
                'ar_conditionexp'
            ),

            generateXPathExpression(
                'Item',
                'alias',
                'ar_SimulationResult',
                'ar_resultname',
                'ar_resultunit',
                'ar_resultvalue',
                'ar_target_met'
            )
        ],
        xPathResults = xPathExpressions.map((expression) =>
            xmlDocument.evaluate(expression, xmlDocument)
        );

    xPathResults.forEach((xPathResult) => {
        while ((xmlElement = xPathResult.iterateNext())) {
            let alias = xmlElement.parentNode.getAttribute('alias'),
                field = xmlElement.nodeName,
                value = xmlElement.textContent;

            tableRows.push({ alias, field, value });
        }
    });

    let tableHtml = generateHtmlTable(tableColumns, tableRows);
    addTableToTheDom(tableHtml);
}

function generateHtmlTable(columns, rows) {
    let tableBuilder = new TableBuilder();

    tableBuilder.addColumns(...columns);
    rows.forEach((row) => tableBuilder.addRow(row));

    return tableBuilder.build();
}

function addTableToTheDom(tableHtml) {
    tableElement = document.createElement('table');
    tableElement.innerHTML = tableHtml;
    document.body.appendChild(tableElement);
}
