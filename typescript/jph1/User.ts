class User {
    id: number;
    name: string;
    username: string;
    email: string;
    address: Address;
    phone: string;
    website: string;
    company: Company;
    constructor(id: number, name: string, email: string);
    constructor(id: number, name: string, email: string, username?: string); 
    constructor(
        id: number,
        name: string,
        username: string,
        email: string,
        address: Address,
        phone: string,
        website: string,
        company: Company
    );
    constructor(
        id: number,
        name: string,
        third: string,
        fourth?: string,
        address?: Address,
        phone?: string,
        website?: string,
        company?: Company
    ) {
        this.id = id;
        this.name = name;
        this.username = address !== undefined ? third : fourth ?? "";
        this.email = address !== undefined ? fourth! : third;
        this.address = address!;
        this.phone = phone!;
        this.website = website!;
        this.company = company!;
    }
}


let geo = new Geo("-37.3159", "81.1496");

let address = new Address(
    "Kulas Light",
    "Apt. 556",
    "Gwenborough",
    "92998-3874",
    geo
);

let company = new Company(
    "Romaguera-Crona",
    "Multi-layered client-server neural-net",
    "harness real-time e-markets"
);

let user = new User(
    1,
    "Leanne Graham",
    "Bret",
    "Sincere@april.biz",
    address,
    "1-770-736-8031 x56442",
    "hildegard.org",
    company
);

console.log(user);