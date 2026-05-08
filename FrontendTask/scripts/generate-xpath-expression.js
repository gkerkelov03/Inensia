function generateXPathExpression(
    tagName,
    attributeName,
    attributeValue,
    ...fieldsNames
) {
    let expression = `//${tagName}[@${attributeName}='${attributeValue}']/`;

    if (fieldsNames.length == 1) {
        expression += fieldsNames[0];
        return expression;
    }

    expression += '*[';

    fieldsNames.forEach((field, index) => {
        if (index) {
            expression += ' or ';
        }

        expression += `self::${field}`;
    });

    expression += ']';

    return expression;
}
