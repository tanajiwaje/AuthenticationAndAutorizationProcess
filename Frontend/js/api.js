const API_BASE = "https://localhost:7265/api";

function getAccessToken() {
    return localStorage.getItem("accessToken");
}

function getRefreshToken() {
    return localStorage.getItem("refreshToken");
}

function setTokens(accessToken, refreshToken) {
    localStorage.setItem("accessToken", accessToken);
    if (refreshToken) {
        localStorage.setItem("refreshToken", refreshToken);
    }
}


function refreshAccessToken() {
    debugger
    return $.ajax({
        url: API_BASE + "/auth/refresh",
        type: "POST",
        contentType: "application/json",
        data: JSON.stringify({
            refreshToken: getRefreshToken()
        })
    });
}