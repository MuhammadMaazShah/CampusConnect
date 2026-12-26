// CampusConnect - small helper scripts

document.addEventListener('DOMContentLoaded', function () {

    // 1. Success messages disappear after 5 seconds
    document.querySelectorAll('.auto-dismiss').forEach(function (el) {
        setTimeout(function () {
            if (window.bootstrap) bootstrap.Alert.getOrCreateInstance(el).close();
        }, 5000);
    });

    // 2. Image preview before upload
    var fileInput = document.getElementById('ImageFile');
    var preview = document.getElementById('imagePreview');
    if (fileInput && preview) {
        fileInput.addEventListener('change', function () {
            if (fileInput.files && fileInput.files[0]) {
                preview.src = URL.createObjectURL(fileInput.files[0]);
                preview.classList.remove('d-none');
            }
        });
    }

    // 3. Show the verification question box only for FOUND reports
    var verifyBox = document.getElementById('verifyBox');
    var typeRadios = document.querySelectorAll('input[name="Type"]');
    function updateVerifyBox() {
        if (!verifyBox) return;
        var checked = document.querySelector('input[name="Type"]:checked');
        var hidden = document.querySelector('input[type="hidden"][name="Type"]');
        var type = checked ? checked.value : (hidden ? hidden.value : 'Lost');
        verifyBox.classList.toggle('d-none', type !== 'Found');
    }
    typeRadios.forEach(function (r) { r.addEventListener('change', updateVerifyBox); });
    updateVerifyBox();

    // 4. Confirmation before delete / dangerous buttons:  <form data-confirm="Are you sure?">
    document.querySelectorAll('form[data-confirm]').forEach(function (form) {
        form.addEventListener('submit', function (e) {
            if (!confirm(form.getAttribute('data-confirm'))) e.preventDefault();
        });
    });
});
