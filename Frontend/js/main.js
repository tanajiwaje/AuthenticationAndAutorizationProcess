$(document).ready(function() {

    const API_BASE_URL="https://localhost:7265/api/auth";

    $("#loginForm").submit(function(e) {
        e.preventDefault();

        const email = $("#email").val();
        const password = $("#password").val();

        $.ajax({
            url: "https://localhost:7265/api/auth/login",
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify({ email: email, password: password }),
            success: function(res) {
                // Save tokens in localStorage
                localStorage.setItem("accessToken", res.accessToken);
                localStorage.setItem("refreshToken", res.refreshToken);

                $("#loginMessage").html("<div class='alert alert-success'>Login Successful!</div>");

                // Redirect to dashboard
                window.location.href = "dashboard.html";
            },
            error: function(err) {
                $("#loginMessage").html("<div class='alert alert-danger'>" + err.responseText + "</div>");
            }
        });
    });

    // REGISTER
    $("#registerForm").submit(function (e) {
        e.preventDefault();

        const email = $("#regEmail").val();
        const password = $("#regPassword").val();

        $.ajax({
            url: `${API_BASE_URL}/register`,
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify({
                email: email,
                password: password
            }),
            success: function (response) {
                $("#registerMessage")
                    .html("<div class='alert alert-success'>Registration successful. Redirecting to login...</div>");

                setTimeout(() => {
                    window.location.href = "http://127.0.0.1:5500/AuthLab.API/Frontend/login.html";
                }, 1500);
            },
            error: function (err) {
                $("#registerMessage")
                    .html("<div class='alert alert-danger'>" + err.responseText + "</div>");
            }
        });
    });


});
