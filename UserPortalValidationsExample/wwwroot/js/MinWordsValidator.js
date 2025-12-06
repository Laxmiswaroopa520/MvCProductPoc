//clinet-side validations
$.validator.addMethod("minwords", function (value, element, param) {
    if (!value) return true;
    return value.trim().split(/\s+/).length >= param;
});

$.validator.unobtrusive.adapters.addSingleVal("minwords", "words");
