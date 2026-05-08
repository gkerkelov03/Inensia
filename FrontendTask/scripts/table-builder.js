class TableBuilder {
    constructor() {
        this.columnNames = [];
        this.rows = [];
    }

    addColumns(...names) {
        this.columnNames.push(...names);
    }

    addRow(row) {
        this.rows.push(row);
    }

    build() {
        let theadHtml = '<thead><tr>',
            tbodyHtml = `<tbody>`;

        this.columnNames.forEach(
            (columnName) => (theadHtml += `<th>${columnName}</th>`)
        );

        this.rows.forEach((row) => {
            tbodyHtml += '<tr>';

            this.columnNames.forEach(
                (columnName) =>
                    (tbodyHtml += `<td>${row[columnName.toLowerCase()]}</td>`)
            );

            tbodyHtml += '</tr>';
        });

        theadHtml += '</tr></thead>';
        tbodyHtml += '</tbody>';

        return `<table>${theadHtml} ${tbodyHtml}</table>`;
    }
}
