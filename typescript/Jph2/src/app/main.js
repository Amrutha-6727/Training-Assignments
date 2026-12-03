"use strict";
var __importDefault = (this && this.__importDefault) || function (mod) {
    return (mod && mod.__esModule) ? mod : { "default": mod };
};
Object.defineProperty(exports, "__esModule", { value: true });
exports.fetchResources = fetchResources;
const Api_services_js_1 = require("./Api-services.js");
const Address_js_1 = require("./Address.js");
const Company_js_1 = require("./Company.js");
const Geo_js_1 = __importDefault(require("./Geo.js"));
const Post_js_1 = require("./Post.js");
const User_js_1 = require("./User.js");
async function fetchResources() {
    const users = await (0, Api_services_js_1.getAll)("users");
    const Posts = await (0, Api_services_js_1.getAll)("posts");
    const postEntities = Posts.map(post => new Post_js_1.Post(post.id, post.userId, post.title, post.body));
    const userEntities = users.map(userResponse => {
        const address = new Address_js_1.Address(userResponse.address.street, userResponse.address.suite, userResponse.address.city, userResponse.address.zipcode, new Geo_js_1.default(userResponse.address.geo.lat, userResponse.address.geo.lng));
        const company = new Company_js_1.Company(userResponse.company.name, userResponse.company.catchPhrase, userResponse.company.bs);
        const userPosts = postEntities.filter(post => post.userId === userResponse.id);
        return new User_js_1.User(userResponse.id, userResponse.name, userResponse.username, userResponse.email, address, userResponse.phone, userResponse.website, company, userPosts);
    });
    const user = await (0, Api_services_js_1.getSingle)("users", 1);
    const singleUser = userEntities.find(item => item.id === user.id);
    console.log("Single User:", singleUser);
    console.log("All Users:", userEntities);
    const post = await (0, Api_services_js_1.getSingle)("posts", 1);
    console.log("Single Post:", post);
    console.log("All Posts:", postEntities);
    const comment = await (0, Api_services_js_1.getSingle)("comments", 1);
    console.log("Single Comment:", comment);
    const comments = await (0, Api_services_js_1.getAll)("comments");
    console.log("All Comments:", comments);
    const todo = await (0, Api_services_js_1.getSingle)("todos", 1);
    console.log("Single Todo:", todo);
    const todos = await (0, Api_services_js_1.getAll)("todos");
    console.log("All Todos:", todos);
}
//# sourceMappingURL=main.js.map