async function fetchResource<T extends object>(
    resource: string,
    mapper: (data: T) => T,
    id: number
): Promise<T>;
async function fetchResource<T extends object>(
    resource: string,
    mapper: (data: T) => T
): Promise<T[]>;
async function fetchResource<T extends object>(
    resource: string,
    mapper: (data: T) => T,
    id?: number
): Promise<T | T[]> {
    const url = `https://jsonplaceholder.typicode.com/${resource}${id === undefined ? "" : `/${id}`}`;
    const response = await fetch(url);

    if (!response.ok) {
        throw new Error(`Failed to fetch ${resource}: ${response.status} ${response.statusText}`);
    }

    const data: unknown = await response.json();

    if (id !== undefined) {
        if (typeof data !== "object" || data === null || Array.isArray(data)) {
            throw new Error(`Expected a single ${resource} object`);
        }
        return mapper(data as T);
    }

    if (!Array.isArray(data)) {
        throw new Error(`Expected a list of ${resource}`);
    }

    return data.map((item: unknown) => {
        if (typeof item !== "object" || item === null || Array.isArray(item)) {
            throw new Error(`Received an invalid ${resource} item`);
        }
        return mapper(item as T);
    });
}

async function getPosts(): Promise<void> {
    const post = await fetchResource<Post>(
        "posts",
        data => new Post(data.id, data.userId, data.title, data.body),
        1
    );
    console.log("Single Post:", post);

    const posts = await fetchResource<Post>(
        "posts",
        data => new Post(data.id, data.userId, data.title, data.body)
    );
    console.log("All Posts:", posts);
}

async function getTodos(): Promise<void> {
    const todos = await fetchResource<Todo>(
        "todos",
        data => new Todo(data.id, data.userId, data.title, data.completed)
    );
    console.log("All Todos:", todos);
}

async function getComments(): Promise<void> {
    const comments = await fetchResource<Coment>(
        "comments",
        data => new Coment(data.id, data.postId, data.name, data.email, data.body)
    );
    console.log("All Comments:", comments);
}

async function main(): Promise<void> {
    await getPosts();
    await getTodos();
    await getComments();
}

void main().catch(error => {
    console.error("Failed to fetch JSONPlaceholder resources:", error);
});
