export async function getSingle<T>(
    resource: string,
    id: number
): Promise<T> {
    const url = `https://jsonplaceholder.typicode.com/${resource}/${id}`;
    const response = await fetch(url);

    if (!response.ok) {
        throw new Error(`Error: ${response.status}`);
    }

    return response.json() as Promise<T>;
}

export async function getAll<T>(resource: string): Promise<T[]> {
    const url = `https://jsonplaceholder.typicode.com/${resource}`;
    const response = await fetch(url);

    if (!response.ok) {
        throw new Error(`Error: ${response.status}`);
    }

    return response.json() as Promise<T[]>;
}

export class ApiService {
    getSingle<T>(resource: string, id: number): Promise<T> {
        return getSingle<T>(resource, id);
    }

    getAll<T>(resource: string): Promise<T[]> {
        return getAll<T>(resource);
    }
}