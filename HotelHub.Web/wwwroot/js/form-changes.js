// Forms marked with data-track-changes:
// - the submit button is enabled only while the form differs from how it was loaded
//   (changing a value back disables it again)
// - leaving the page with unsaved changes asks for confirmation
// data-dirty="true" makes the form start as changed (e.g. returned by the server with validation errors).
(function () {
    document.querySelectorAll('form[data-track-changes]').forEach(form => {
        const snapshot = () => new URLSearchParams(new FormData(form)).toString();
        const initial = snapshot();
        const startsDirty = form.dataset.dirty === 'true';
        const submit = form.querySelector('[type=submit]');
        let submitting = false;

        const isDirty = () => startsDirty || snapshot() !== initial;
        const update = () => {
            submitting = false; // an edit after a blocked submit (client validation) re-arms the warning
            if (submit) submit.disabled = !isDirty();
        };

        form.addEventListener('input', update);
        form.addEventListener('change', update);
        form.addEventListener('submit', () => { submitting = true; });

        window.addEventListener('beforeunload', e => {
            if (!submitting && isDirty()) {
                e.preventDefault();
                e.returnValue = ''; // older browsers need it to show the prompt
            }
        });

        update();
    });
})();
