document.addEventListener("DOMContentLoaded", function () {
    const btnToggle = document.getElementById("btn-toggle");
    const sidebar = document.getElementById("sidebar");

    btnToggle.addEventListener("click", function () {
        sidebar.classList.toggle("closed");
    });
});
