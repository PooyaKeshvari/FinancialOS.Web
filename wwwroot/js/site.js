(function() {
    const revealElements = document.querySelectorAll('.reveal');
    revealElements.forEach((el, i) => {
        el.style.animationDelay = `${i * 70}ms`;
    });
})();