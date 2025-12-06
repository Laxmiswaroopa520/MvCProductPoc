// ------------------ NotAdminUsername ------------------
$.validator.addMethod("notadmin", function (value) {
    if (!value) return true;
    const v = value.toLowerCase();
    return v !== "admin" && v !== "root" && v !== "system";
});

$.validator.addAdapter("notadmin", function (options) {
    options.rules["notadmin"] = true;
    options.messages["notadmin"] = options.message;
});

// ------------------ PhoneNumber ------------------
$.validator.addMethod("phonenumber", function (value) {
    if (!value) return true;
    return /^[6-9]\d{9}$/.test(value);
});

$.validator.addAdapter("phonenumber", function (options) {
    options.rules["phonenumber"] = true;
    options.messages["phonenumber"] = options.message;
});
