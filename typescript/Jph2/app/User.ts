import  { Address } from "./Address.js";
import  { Company } from "./Company.js";
import   { Post } from "./Post.js";

export class User {
    id: number;
    name: string;
    username: string;
    email: string;
    address: Address;
    phone: string;
    website: string;
    company: Company;
    posts: Post[];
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
        company: Company,
        posts?: Post[]
    );
    constructor(
        id: number,
        name: string,
        third: string,
        fourth?: string,
        address?: Address,
        phone?: string,
        website?: string,
        company?: Company,
        posts?: Post[]
    ) {
        this.id = id;
        this.name = name;
        this.username = address !== undefined ? third : fourth ?? "";
        this.email = address !== undefined ? fourth! : third;
        this.address = address!;
        this.phone = phone!;
        this.website = website!;
        this.company = company!;
        this.posts = posts ?? [];
    }
}