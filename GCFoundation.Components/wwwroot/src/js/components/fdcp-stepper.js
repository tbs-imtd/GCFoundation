document.addEventListener("DOMContentLoaded", function () {

    var activeStep = document.querySelector('.fdcp-stepper[data-fdcp-stepper-focus] [aria-current="step"]');
    if (!activeStep) {
        return;
    }

    // GCDS components around the stepper (e.g. gcds-container) re-render their content when they load,
    // which drops focus back to the page, so wait until they are ready before moving focus.
    var customAncestors = [];
    for (var element = activeStep.parentElement; element; element = element.parentElement) {
        if (element.localName.indexOf("-") !== -1) {
            customAncestors.push(element);
        }
    }

    Promise.all(customAncestors.map(function (ancestor) {
        return customElements.whenDefined(ancestor.localName).then(function () {
            return typeof ancestor.componentOnReady === "function" ? ancestor.componentOnReady() : null;
        });
    })).then(function () {
        // Leave focus alone if it was already moved while waiting, e.g. by the user or another script.
        if (document.activeElement && document.activeElement !== document.body) {
            return;
        }

        activeStep.focus();
    });
});
