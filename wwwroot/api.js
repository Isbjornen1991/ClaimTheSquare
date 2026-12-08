async function callApi(path, options = {}) {
    const response = await fetch(path, options);
    if (!response.ok) {
        throw new Error(`${options.method ?? 'GET'} ${path} ga HTTP ${response.status}`);
    }
    if (response.status === 204) {
        return null;
    }
    return response.json();
}

function apiGet(path) {
    return callApi(path);
}

function apiPost(path, data) {
    return callApi(path, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(data)
    });
}
