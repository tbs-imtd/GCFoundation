document.addEventListener("DOMContentLoaded", function () {

    // GCDS only focuses the error summary after a client-side submit. Server errors (error-links) are already
    // on the page when it loads, so move focus to the summary for screen readers to announce them.
    var errorSummary = document.querySelector("gcds-error-summary[error-links]");
    if (!errorSummary) {
        return;
    }

    // GCDS components (the summary and those around it, e.g. gcds-container) re-render their content when they load,
    // which drops focus back to the page, so wait until they are ready before moving focus.
    var customElementsToWaitFor = [];
    for (var element = errorSummary; element; element = element.parentElement) {
        if (element.localName.indexOf("-") !== -1) {
            customElementsToWaitFor.push(element);
        }
    }

    Promise.all(customElementsToWaitFor.map(function (customElement) {
        return customElements.whenDefined(customElement.localName).then(function () {
            return typeof customElement.componentOnReady === "function" ? customElement.componentOnReady() : null;
        });
    })).then(function () {
        // Leave focus alone if it was already moved while waiting, e.g. by the user or another script.
        if (document.activeElement && document.activeElement !== document.body) {
            return;
        }

        var summary = errorSummary.shadowRoot && errorSummary.shadowRoot.querySelector(".gcds-error-summary");
        if (summary) {
            summary.focus();
        }
    });
});

// A summary with error-links stops listening for client-side errors for good, so it would keep showing the server
// errors on the next submit. Swap it for a listening summary before the fields validate (capture phase).
document.addEventListener("submit", function (event) {

    var serverSummary = event.target.querySelector("gcds-error-summary[error-links]");
    if (!serverSummary) {
        return;
    }

    var listeningSummary = document.createElement("gcds-error-summary");
    Array.prototype.forEach.call(serverSummary.attributes, function (attribute) {
        if (attribute.name !== "error-links") {
            listeningSummary.setAttribute(attribute.name, attribute.value);
        }
    });

    serverSummary.replaceWith(listeningSummary);
}, true);
