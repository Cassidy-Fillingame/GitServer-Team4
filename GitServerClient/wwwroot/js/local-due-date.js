const dueDateFormatter = new Intl.DateTimeFormat(undefined, {
    dateStyle: "medium",
    timeStyle: "short"
});

function formatDueDate(element) {
    const instant = new Date(element.dateTime);
    if (!Number.isNaN(instant.getTime())) {
        element.textContent = dueDateFormatter.format(instant);
    }
}

function formatDueDates(root) {
    if (root instanceof HTMLTimeElement && root.hasAttribute("data-local-time")) {
        formatDueDate(root);
    }

    if (root.querySelectorAll) {
        root.querySelectorAll("time[data-local-time]").forEach(formatDueDate);
    }
}

formatDueDates(document);

const dueDateObserver = new MutationObserver(records => {
    for (const record of records) {
        for (const node of record.addedNodes) {
            if (node instanceof Element) {
                formatDueDates(node);
            }
        }
    }
});

dueDateObserver.observe(document.body, { childList: true, subtree: true });
