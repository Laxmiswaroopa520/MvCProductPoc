//Custom client-side
//client-side validations
$.validator.addMethod("noadmin", function (value) {
    if (!value) return true;
    return value.toLowerCase().indexOf("admin") === -1;
});

$.validator.unobtrusive.adapters.addBool("noadmin");
