// Small usability helpers for the booking form:
//  - the end time can't be set before the start time
//  - moving the start keeps the same duration
(function () {
    var start = document.getElementById("Start");
    var end = document.getElementById("End");
    if (!start || !end) return;

    function toLocalInput(date) {
        var pad = function (n) { return String(n).padStart(2, "0"); };
        return date.getFullYear() + "-" + pad(date.getMonth() + 1) + "-" + pad(date.getDate()) +
            "T" + pad(date.getHours()) + ":" + pad(date.getMinutes());
    }

    var lastStart = start.value ? new Date(start.value) : null;

    start.addEventListener("change", function () {
        if (!start.value) return;
        var newStart = new Date(start.value);
        end.min = start.value;
        if (lastStart && end.value) {
            var duration = new Date(end.value) - lastStart;
            if (duration > 0) end.value = toLocalInput(new Date(newStart.getTime() + duration));
        }
        if (!end.value || new Date(end.value) <= newStart) {
            end.value = toLocalInput(new Date(newStart.getTime() + 60 * 60 * 1000));
        }
        lastStart = newStart;
    });

    if (start.value) end.min = start.value;
})();
