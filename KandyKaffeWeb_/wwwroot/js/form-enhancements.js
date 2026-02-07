(() => {
    const initializeValidation = () => {
        const forms = document.querySelectorAll('.needs-validation');
        if (forms.length === 0) {
            return;
        }

        Array.prototype.slice.call(forms).forEach((form) => {
            form.addEventListener('submit', (event) => {
                if (!form.checkValidity()) {
                    event.preventDefault();
                    event.stopPropagation();
                }
                form.classList.add('was-validated');
            }, false);
        });
    };

    const initializeUppercaseInputs = () => {
        const uppercaseInputs = document.querySelectorAll('[data-uppercase="true"]');
        uppercaseInputs.forEach((input) => {
            input.addEventListener('input', (e) => {
                e.target.value = e.target.value.toUpperCase().replace(/[^A-Z0-9]/g, '');
            });
        });
    };

    const addValidationIcons = () => {
        const validationMessages = document.querySelectorAll('.category-validation-message span.field-validation-error, .validation-message span.field-validation-error');
        validationMessages.forEach((span) => {
            if (span.textContent.trim() && !span.querySelector('i')) {
                const icon = document.createElement('i');
                icon.className = 'bi bi-exclamation-triangle-fill me-2';
                span.insertBefore(icon, span.firstChild);
            }
        });
    };

    const observeValidationMessages = () => {
        const containers = document.querySelectorAll('.category-validation-message, .validation-message');
        if (containers.length === 0) {
            return;
        }

        const observer = new MutationObserver(addValidationIcons);
        containers.forEach((container) => {
            observer.observe(container, { childList: true, subtree: true });
        });
    };

    document.addEventListener('DOMContentLoaded', () => {
        initializeValidation();
        initializeUppercaseInputs();
        addValidationIcons();
        observeValidationMessages();
    });
})();

