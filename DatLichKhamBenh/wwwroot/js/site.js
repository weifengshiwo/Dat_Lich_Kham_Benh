// BookingCare - jQuery + Ajax (CMP175 - Bài 8)
var BookingCare = (function () {
    function getInitials(name) {
        if (!name) return "?";
        var parts = name.replace(/^(Bác sĩ|ThS\.|BS\.|BSCKI)\s*/i, "").trim().split(/\s+/);
        if (parts.length >= 2) {
            return (parts[parts.length - 2][0] + parts[parts.length - 1][0]).toUpperCase();
        }
        return parts[0] ? parts[0][0].toUpperCase() : "?";
    }

    function initAvatars() {
        $(".bc-avatar").each(function () {
            var name = $(this).data("name");
            $(this).attr("data-initials", getInitials(name));
        });
    }

    function renderDoctorCards(doctors, container) {
        var $container = $(container);
        $container.empty();

        if (!doctors || doctors.length === 0) {
            $container.html(
                '<div class="col-12 text-center py-5 text-muted">' +
                '<i class="bi bi-search display-4"></i><p class="mt-3">Không tìm thấy bác sĩ.</p></div>'
            );
            return;
        }

        doctors.forEach(function (d) {
            var hocVi = d.hocVi ? '<span class="bc-badge-hocvi">' + d.hocVi + "</span>" : "";
            var coSo = d.coSoYTe
                ? '<p class="bc-card-clinic small text-muted mb-2"><i class="bi bi-geo-alt"></i> ' + d.coSoYTe + "</p>"
                : "";
            var html =
                '<div class="col-md-6 col-lg-4">' +
                '<div class="bc-card bc-card-doctor h-100">' +
                '<div class="bc-card-img-wrap"><div class="bc-avatar" data-name="' +
                d.hoTen +
                '">' +
                hocVi +
                "</div></div>" +
                '<div class="bc-card-body">' +
                '<h5 class="bc-card-title"><a href="' +
                d.urlChiTiet +
                '">' +
                d.hoTen +
                "</a></h5>" +
                coSo +
                '<p class="bc-card-desc">' +
                (d.moTa || "") +
                "</p>" +
                '<div class="bc-card-actions">' +
                '<a href="' +
                d.urlChiTiet +
                '" class="btn btn-outline-bc btn-sm">Xem thêm</a> ' +
                '<a href="' +
                d.urlDatLich +
                '" class="btn btn-bc-primary btn-sm">Đặt lịch</a>' +
                "</div></div></div></div>";
            $container.append(html);
        });

        initAvatars();
    }

    function initAjaxSearch(inputSelector, resultSelector) {
        var timer;
        $(inputSelector).on("input", function () {
            var q = $(this).val();
            clearTimeout(timer);
            timer = setTimeout(function () {
                $.getJSON("/api/BacSi/tim-kiem", { q: q }, function (data) {
                    renderDoctorCards(data, resultSelector);
                });
            }, 350);
        });
    }

    $(document).ready(function () {
        initAvatars();
    });

    return {
        initAvatars: initAvatars,
        initAjaxSearch: initAjaxSearch,
        renderDoctorCards: renderDoctorCards
    };
})();
