// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
document.addEventListener("DOMContentLoaded", function () {
    // Çıkış yap butonunu seçiyoruz
    const logoutBtn = document.getElementById('logoutBtn');

    if (logoutBtn) {
        logoutBtn.addEventListener('click', function (e) {
            e.preventDefault(); // Butonun varsayılan link davranışını engelle

            // 1. Tarayıcı hafızasındaki token'ı tamamen temizle
            localStorage.removeItem('flashcore_token');

            // Eğer ileride kullanıcı adı, rolü vb. bilgileri de local'de tutarsan onları da burada silebilirsin:
            // localStorage.removeItem('user_info');

            // 2. Kullanıcıyı ziyaretçi ana sayfasına yönlendir
            // Sayfa yenilendiğinde token bulunamayacağı için otomatik olarak Landing Page açılacaktır.
            window.location.href = '/';
        });
    }
});