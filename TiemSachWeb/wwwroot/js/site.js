document.addEventListener("DOMContentLoaded", function () {
    const btnTop = document.getElementById("btnTop");
    if (!btnTop) return;

    function toggleBtn() {
        if (window.scrollY > 0) {
            btnTop.style.display = "flex";
        } else {
            btnTop.style.display = "none";
        }
    }

    window.addEventListener("scroll", toggleBtn);
    toggleBtn();

    btnTop.addEventListener("click", function () {
        window.scrollTo({ top: 0, behavior: "smooth" });
    });
});
