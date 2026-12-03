import { getAll, getSingle } from "./Api-services.js";
import { Address } from "./Address.js";
import { Company } from "./Company.js";
import Geo from "./Geo.js";
import { Post } from "./Post.js";
import { User } from "./User.js";
import  {
    CommentResponse,
    PostResponse,
    TodoResponse,
    UserResponse
} from "./Api-responses.js";

export async function fetchResources(): Promise<void> {
    const users = await getAll<UserResponse>("users");
    const Posts = await getAll<PostResponse>("posts");

    const postEntities = Posts.map(post =>
        new Post(post.id, post.userId, post.title, post.body)
    );

    const userEntities = users.map(userResponse => {
        const address = new Address(
            userResponse.address.street,
            userResponse.address.suite,
            userResponse.address.city,
            userResponse.address.zipcode,
            new Geo(
                userResponse.address.geo.lat,
                userResponse.address.geo.lng
            )
        );
        const company = new Company(
            userResponse.company.name,
            userResponse.company.catchPhrase,
            userResponse.company.bs
        );
        const userPosts = postEntities.filter(
            post => post.userId === userResponse.id
        );

        return new User(
            userResponse.id,
            userResponse.name,
            userResponse.username,
            userResponse.email,
            address,
            userResponse.phone,
            userResponse.website,
            company,
            userPosts
        );
    });

    const user = await getSingle<UserResponse>("users", 1);
    const singleUser = userEntities.find(item => item.id === user.id);
    console.log("Single User:", singleUser);
    console.log("All Users:", userEntities);

    const post = await getSingle<PostResponse>("posts", 1);
    console.log("Single Post:", post);
    console.log("All Posts:", postEntities);

    const comment = await getSingle<CommentResponse>("comments", 1);
    console.log("Single Comment:", comment);

    const comments = await getAll<CommentResponse>("comments");
    console.log("All Comments:", comments);

    const todo = await getSingle<TodoResponse>("todos", 1);
    console.log("Single Todo:", todo);

    const todos = await getAll<TodoResponse>("todos");
    console.log("All Todos:", todos);
}