document.addEventListener('DOMContentLoaded', () => {
    activateSidebarLinks();
});

function activateSidebarLinks() {
    const navLinks = document.querySelectorAll('#sidebar .nav-link');

    navLinks.forEach(link => {
        link.addEventListener('click', function () {
            navLinks.forEach(item => item.classList.remove('active'));
            this.classList.add('active');
        });
    });
}
setTimeout(() => {
    const toast = document.getElementById("topbarToast");

    if (toast) {
        toast.style.opacity = "0";
        toast.style.transform = "translateY(-6px)";
        toast.style.transition = "0.3s ease";

        setTimeout(() => {
            toast.remove();
        }, 300);
    }
}, 3000);