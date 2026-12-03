"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.ApiService = void 0;
exports.getSingle = getSingle;
exports.getAll = getAll;
async function getSingle(resource, id) {
    const url = `https://jsonplaceholder.typicode.com/${resource}/${id}`;
    const response = await fetch(url);
    if (!response.ok) {
        throw new Error(`Error: ${response.status}`);
    }
    return response.json();
}
async function getAll(resource) {
    const url = `https://jsonplaceholder.typicode.com/${resource}`;
    const response = await fetch(url);
    if (!response.ok) {
        throw new Error(`Error: ${response.status}`);
    }
    return response.json();
}
class ApiService {
    getSingle(resource, id) {
        return getSingle(resource, id);
    }
    getAll(resource) {
        return getAll(resource);
    }
}
exports.ApiService = ApiService;
//# sourceMappingURL=Api-services.js.map