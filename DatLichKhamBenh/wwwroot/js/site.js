var BookingCare = (function () {
    function getSessionId() {
        var key = localStorage.getItem("bookingcare_chat_session");
        if (!key) {
            key = "S" + Date.now();
            localStorage.setItem("bookingcare_chat_session", key);
        }
        return key;
    }

    function getInitials(name) {
        if (!name) return "?";
        var parts = name.replace(/^(Bac si|ThS\.|BS\.|BSCKI)\s*/i, "").trim().split(/\s+/);
        if (parts.length >= 2) return (parts[parts.length - 2][0] + parts[parts.length - 1][0]).toUpperCase();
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
            $container.html('<div class="col-12 text-center py-5 text-muted"><p>No doctor found.</p></div>');
            return;
        }

        doctors.forEach(function (d) {
            var html = '<div class="col-md-6 col-lg-4">'
                + '<div class="bc-card h-100"><div class="bc-card-body">'
                + '<h5 class="bc-card-title"><a href="' + d.urlChiTiet + '">' + d.hoTen + '</a></h5>'
                + '<p class="bc-card-desc">' + (d.moTa || "") + '</p>'
                + '<div class="bc-card-actions">'
                + '<a href="' + d.urlChiTiet + '" class="btn btn-outline-bc btn-sm">Chi tiet</a>'
                + '<a href="' + d.urlDatLich + '" class="btn btn-bc-primary btn-sm">Dat lich</a>'
                + '</div></div></div></div>';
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
                $.getJSON("/api/BacSiApi/tim-kiem", { q: q }, function (data) {
                    renderDoctorCards(data, resultSelector);
                });
            }, 350);
        });
    }

    function initDoctorByFacility(facilitySelector, doctorSelector) {
        $(facilitySelector).on("change", function () {
            var facilityId = $(this).val();
            var $doctor = $(doctorSelector);
            $doctor.html('<option value="">-- Chon bac si --</option>');
            if (!facilityId) return;

            $.getJSON("/api/BacSiApi/theo-co-so", { coSoYTeId: facilityId }, function (items) {
                items.forEach(function (d) {
                    $doctor.append('<option value="' + d.id + '">' + d.hoTen + '</option>');
                });
            });
        });
    }

    function initChatBox() {
        var sessionId = getSessionId();
        function renderMessages(messages) {
            var $box = $("#chatMessages");
            $box.empty();
            messages.forEach(function (m) {
                var cls = m.tuNguoiDung ? "chat-user" : "chat-bot";
                $box.append('<div class="chat-msg ' + cls + '">' + m.noiDung + '</div>');
            });
            if ($box[0]) $box.scrollTop($box[0].scrollHeight);
        }

        function loadMessages() {
            $.getJSON("/api/ChatApi/messages", { sessionId: sessionId }, function (messages) {
                renderMessages(messages);
            });
        }

        $("#chatToggle").on("click", function () {
            $("#chatPanel").toggleClass("d-none");
            if (!$("#chatPanel").hasClass("d-none")) loadMessages();
        });

        $("#chatSend").on("click", function () {
            var text = $("#chatInput").val();
            if (!text) return;
            $.ajax({
                url: "/api/ChatApi/send",
                method: "POST",
                contentType: "application/json",
                data: JSON.stringify({ sessionId: sessionId, noiDung: text }),
                success: function () { $("#chatInput").val(""); loadMessages(); }
            });
        });
    }

    $(document).ready(function () {
        initAvatars();
        initChatBox();
    });

    return {
        initAvatars: initAvatars,
        initAjaxSearch: initAjaxSearch,
        initDoctorByFacility: initDoctorByFacility
    };
})();
