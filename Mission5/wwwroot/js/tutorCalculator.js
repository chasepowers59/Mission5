// wwwroot/js/tutorCalculator.js
// Requires jQuery to be loaded before this script.

$(function () {
    function showError(message) {
        $("#hoursError").text(message).show();
        $("#totalOutput").val("");
    }

    function clearError() {
        $("#hoursError").hide().text("");
    }

    $("#calcBtn").on("click", function () { // when useer pressed button, all of this is run.
        clearError();

        // Read inputs
        const hoursRaw = $("#hoursInput").val(); // we pull the numbers from the frontend and store them as variables
        const rateRaw = $("#rateInput").val();

        // Parse as numbers
        const hours = parseFloat(hoursRaw);
        const rate = parseFloat(rateRaw);

        // Validate
        if (hoursRaw === "" || Number.isNaN(hours)) {
            showError("Please enter the number of hours.");
            return;
        }

        if (hours <= 0) {
            showError("Hours must be a positive number.");
            return;
        }

        if (Number.isNaN(rate) || rate <= 0) {
            // Should not happen since rate is fixed/readonly, but safe guard anyway
            showError("Hourly rate is invalid.");
            return;
        }

        // Calculate total (currency formatting)
        const total = hours * rate;
        $("#totalOutput").val(total.toFixed(2));
    });

    // Optional: clear error as user types
    $("#hoursInput").on("input", function () {
        clearError();
    });
});
