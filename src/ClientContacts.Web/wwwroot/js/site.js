// AJAX behaviour for the list pages and the client/contact forms.
// Markup opts in with data-* attributes, so the same code serves both entities:
//   [data-list-container]  list page container, filled from data-list-url
//   [data-ajax-form]       form saved with fetch; 400 errors shown next to fields
//   [data-links-tab]       the Contact(s)/Client(s) tab; its partial loads from data-links-url
//   [data-link-form]       "Link" form inside that tab
//   a[data-unlink]         "Unlink" link inside that tab (sent as HTTP DELETE)
(() => {
    "use strict";

    // ---------- helpers ----------

    const antiforgeryToken = () =>
        document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? "";

    /** fetch() that always sends the antiforgery token, which the server requires on POST/DELETE. */
    const send = (url, options = {}) =>
        fetch(url, { ...options, headers: { RequestVerificationToken: antiforgeryToken(), ...options.headers } });

    async function loadInto(container, url) {
        try {
            const response = await fetch(url);
            if (!response.ok) {
                throw new Error(`HTTP ${response.status}`);
            }
            container.innerHTML = await response.text();
        } catch {
            container.innerHTML = '<p class="text-danger">Could not load the data. Please refresh the page.</p>';
        }
    }

    function showMessage(element, message, kind) {
        element.textContent = message;
        element.className = `alert alert-${kind}`;
    }

    function hideMessage(element) {
        element.textContent = "";
        element.className = "alert d-none";
    }

    // ---------- list pages ----------

    document.querySelectorAll("[data-list-container]").forEach(container =>
        loadInto(container, container.dataset.listUrl));

    // ---------- form save ----------

    function clearFieldErrors(form) {
        form.querySelectorAll("[data-valmsg-for]").forEach(span => {
            span.textContent = "";
            span.classList.replace("field-validation-error", "field-validation-valid");
        });
        form.querySelectorAll(".is-invalid").forEach(input => input.classList.remove("is-invalid"));
    }

    /** errors: { "Email": ["This email address is already in use."], ... } from the server's 400 response. */
    function showFieldErrors(form, errors) {
        for (const [field, messages] of Object.entries(errors)) {
            const span = form.querySelector(`[data-valmsg-for="${field}"]`);
            if (span) {
                span.textContent = messages.join(" ");
                span.classList.replace("field-validation-valid", "field-validation-error");
            }
            form.querySelector(`[name="${field}"]`)?.classList.add("is-invalid");
        }
    }

    /** After a save, turn a "new" form into an "edit" form without reloading the page. */
    function applySaved(form, saved) {
        form.querySelector('[name="Id"]').value = saved.id;

        const title = document.querySelector("[data-form-title]");
        if (title) {
            title.textContent = saved.title;
            document.title = `${saved.title} - Clients & Contacts`;
        }

        const codeGroup = document.querySelector("[data-code-group]");
        if (codeGroup && saved.clientCode) {
            codeGroup.querySelector("input").value = saved.clientCode;
            codeGroup.hidden = false;
        }

        const linksTab = document.querySelector("[data-links-tab]");
        if (linksTab) {
            linksTab.dataset.linksUrl = saved.linksUrl;
            linksTab.disabled = false;
        }

        history.replaceState(null, "", saved.editUrl);
    }

    async function saveForm(form) {
        // Same rules as the C# attributes, run in the browser first (jquery-validation-unobtrusive).
        if (window.jQuery?.fn.valid && !window.jQuery(form).valid()) {
            return;
        }

        const status = form.querySelector("[data-form-status]");
        const button = form.querySelector('[type="submit"]');
        clearFieldErrors(form);
        hideMessage(status);
        button.disabled = true;

        try {
            const response = await send(form.action, { method: "POST", body: new FormData(form) });

            if (response.status === 400) {
                const problem = await response.json();
                showFieldErrors(form, problem.errors ?? {});
                showMessage(status, "Please correct the highlighted fields.", "danger");
                return;
            }
            if (!response.ok) {
                throw new Error(`HTTP ${response.status}`);
            }

            applySaved(form, await response.json());
            showMessage(status, "Saved.", "success");
        } catch {
            showMessage(status, "Something went wrong while saving. Please try again.", "danger");
        } finally {
            button.disabled = false;
        }
    }

    // ---------- link / unlink tab ----------

    async function reloadLinks() {
        const tab = document.querySelector("[data-links-tab]");
        await loadInto(document.querySelector("[data-links-container]"), tab.dataset.linksUrl);
    }

    async function changeLink(url, options) {
        const status = document.querySelector("[data-links-status]");
        hideMessage(status);
        try {
            const response = await send(url, options);
            // 404 on unlink means it was already gone; refreshing the list shows the true state.
            if (!response.ok && response.status !== 404) {
                throw new Error(`HTTP ${response.status}`);
            }
        } catch {
            showMessage(status, "The change could not be saved. Please try again.", "danger");
        }
        await reloadLinks();
    }

    document.addEventListener("shown.bs.tab", event => {
        if (event.target.matches("[data-links-tab]")) {
            reloadLinks();
        }
    });

    // ---------- event wiring (delegated, so partials loaded later work too) ----------

    document.addEventListener("submit", event => {
        const form = event.target;
        if (form.matches("[data-ajax-form]")) {
            event.preventDefault();
            saveForm(form);
        } else if (form.matches("[data-link-form]")) {
            event.preventDefault();
            changeLink(form.action, { method: "POST", body: new FormData(form) });
        }
    });

    document.addEventListener("click", event => {
        const unlink = event.target.closest("a[data-unlink]");
        if (unlink) {
            event.preventDefault();
            changeLink(unlink.href, { method: "DELETE" });
        }
    });
})();
