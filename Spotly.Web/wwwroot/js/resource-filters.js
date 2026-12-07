(function () {
    var form = document.getElementById("resource-filters");
    if (!form) return;

    form.querySelectorAll("[data-auto-submit]").forEach(function (field) {
        field.addEventListener("change", function () {
            form.requestSubmit ? form.requestSubmit() : form.submit();
        });
    });
})();
