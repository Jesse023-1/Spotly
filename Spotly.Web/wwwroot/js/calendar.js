(function () {
    var form = document.getElementById('calendar-filters');
    if (!form) return;

    var category = form.querySelector('[data-cal-category]');
    var resource = form.querySelector('[data-cal-resource]');

    category.addEventListener('change', function () {
        resource.value = '';
        form.submit();
    });

    resource.addEventListener('change', function () {
        form.submit();
    });
})();
