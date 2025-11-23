const API_BASE_URL = "http://localhost:5198";

function getToken() {
    return localStorage.getItem("ig_token") || "";
}

function authHeaders() {
    const token = getToken();
    return token
        ? { "Authorization": `Bearer ${token}` }
        : {};
}

async function apiGet(path, opts = {}) {
    const res = await fetch(API_BASE_URL + path, {
        method: "GET",
        headers: {
            "Content-Type": "application/json",
            ...authHeaders(),
            ...(opts.headers || {})
        }
    });

    if (!res.ok) {
        throw await buildError(res);
    }

    return res.json();
}

async function apiPost(path, body = null, opts = {}) {
    const res = await fetch(API_BASE_URL + path, {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
            ...authHeaders(),
            ...(opts.headers || {})
        },
        body: body ? JSON.stringify(body) : null
    });

    if (!res.ok) {
        throw await buildError(res);
    }

    if (res.status === 204) return null;
    return res.json();
}

async function apiDelete(path, opts = {}) {
    const res = await fetch(API_BASE_URL + path, {
        method: "DELETE",
        headers: {
            "Content-Type": "application/json",
            ...authHeaders(),
            ...(opts.headers || {})
        }
    });

    if (!res.ok && res.status !== 204) {
        throw await buildError(res);
    }

    return true;
}

async function buildError(res) {
    if (res.status === 401) {
        return new Error("Please sign in to your account to continue.");
    }
    
    let msg = `Error ${res.status}`;
    try {
        const data = await res.json();
        if (data && data.error) {
            msg = data.error;
        } else if (data && data.title) {
            msg = data.title;
        }
    } catch {
        
    }
    return new Error(msg);
}