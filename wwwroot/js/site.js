function updateThemeButton() {
    var btn = document.getElementById("themeToggleBtn");
    if (!btn) return;
    var isDark = document.body.classList.contains("dark-theme");
    btn.textContent = isDark ? "Açık Mod" : "Koyu Mod";
    btn.setAttribute("aria-label", "Temayı değiştir");
}

function toggleTheme() {
    document.body.classList.toggle("dark-theme");
    var theme = document.body.classList.contains("dark-theme") ? "dark" : "light";
    localStorage.setItem("theme", theme);
    updateThemeButton();
}

function initUploadForm(formSelector, fileInputId, submitBtnId, errorSelector, defaultBtnText, extraBeforeUpload) {
    var activeXhr = null;

    $(formSelector).on("submit", function (e) {
        $(errorSelector).text("");

        var fileInput = document.getElementById(fileInputId);
        var hasFile = fileInput && fileInput.files && fileInput.files.length > 0;

        if (hasFile && fileInput.files[0].size > 500 * 1024 * 1024) {
            $(errorSelector).text("Dosya boyutu en fazla 500 MB olabilir.");
            return false;
        }

        if ($.fn.valid && $(this).data("validator") && !$(this).valid()) {
            return false;
        }

        if (extraBeforeUpload && extraBeforeUpload(hasFile) === false) {
            return false;
        }

        if (!hasFile) {
            $(submitBtnId).prop("disabled", true).text("Yükleniyor...");
            return true;
        }

        e.preventDefault();
        var formData = new FormData(this);
        var $progressWrap = $("#uploadProgressWrap");
        var $progressBar = $("#uploadProgressBar");

        $(submitBtnId).prop("disabled", true).text("Yükleniyor...");
        $progressWrap.removeClass("d-none");
        $progressBar.css("width", "0%").text("0%");

        activeXhr = $.ajax({
            url: $(this).attr("action"),
            type: "POST",
            data: formData,
            processData: false,
            contentType: false,
            xhr: function () {
                var xhr = new window.XMLHttpRequest();
                xhr.upload.onprogress = function (evt) {
                    if (evt.lengthComputable) {
                        var percent = Math.round((evt.loaded / evt.total) * 100);
                        $progressBar.css("width", percent + "%").text(percent + "%");
                    }
                };
                activeXhr = xhr;
                return xhr;
            },
            success: function (html, status, jqXHR) {
                var targetUrl = activeXhr && activeXhr.responseURL ? activeXhr.responseURL : "";
                document.open();
                document.write(html);
                document.close();
                if (targetUrl && targetUrl !== window.location.href) {
                    history.replaceState(null, "", targetUrl);
                }
            },
            error: function (jqXHR, textStatus) {
                $progressWrap.addClass("d-none");
                $(submitBtnId).prop("disabled", false).text(defaultBtnText);
                if (textStatus === "abort") {
                    $(errorSelector).text("Yükleme iptal edildi.");
                } else {
                    $(errorSelector).text("Dosya yüklenirken bir hata oluştu.");
                }
            }
        });
    });

    $("#cancelUploadBtn").on("click", function () {
        if (activeXhr) {
            activeXhr.abort();
            activeXhr = null;
        }
    });
}

document.addEventListener("DOMContentLoaded", updateThemeButton);
