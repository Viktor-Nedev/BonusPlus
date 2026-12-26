// Мобилното меню: отваря и затваря питата на цял екран.
(function () {
    const nav = document.getElementById('comb-nav');
    const openButton = document.getElementById('nav-open');
    const closeButton = document.getElementById('nav-close');
    if (!nav || !openButton || !closeButton) return;

    function setOpen(isOpen) {
        document.body.classList.toggle('nav-open', isOpen);
        openButton.setAttribute('aria-expanded', isOpen);
        (isOpen ? closeButton : openButton).focus();
    }

    openButton.addEventListener('click', () => setOpen(true));
    closeButton.addEventListener('click', () => setOpen(false));
    document.addEventListener('keydown', (e) => {
        if (e.key === 'Escape' && document.body.classList.contains('nav-open')) setOpen(false);
    });
})();

// Формите с data-confirm питат, преди да изпратят заявката (например при изтриване).
document.addEventListener('submit', (e) => {
    const question = e.target.dataset.confirm;
    if (question && !confirm(question)) e.preventDefault();
});

// Менютата с data-autosubmit изпращат формата си веднага след избор.
document.addEventListener('change', (e) => {
    if (e.target.matches('[data-autosubmit]')) e.target.form.submit();
});
