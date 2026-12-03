"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.User = void 0;
class User {
    id;
    name;
    username;
    email;
    address;
    phone;
    website;
    company;
    posts;
    constructor(id, name, third, fourth, address, phone, website, company, posts) {
        this.id = id;
        this.name = name;
        this.username = address !== undefined ? third : fourth ?? "";
        this.email = address !== undefined ? fourth : third;
        this.address = address;
        this.phone = phone;
        this.website = website;
        this.company = company;
        this.posts = posts ?? [];
    }
}
exports.User = User;
//# sourceMappingURL=User.js.map