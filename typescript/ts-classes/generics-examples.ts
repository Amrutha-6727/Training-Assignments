class Employee{
    constructor(public employeeId: number, public employeeName: string, public employeecity: string) {
}
}
class Order{
    constructor(public orderId: number, public orderDate: Date, public requireddate: Date,public quantity: number) {
    }
}
const e1: Employee = new Employee(1, "John Doe", "New York");
const e2: Employee = new Employee(2, "Jane Smith", "Los Angeles");

const o1: Order = new Order(101, new Date(), new Date(), 5);    
const o2: Order = new Order(102, new Date(), new Date(), 10);

//T-type parameter is used to make the interface generic and reusable for different types of data. The interface defines a set of common CRUD operations that can be implemented for any type T, allowing for flexibility and code reusability.
interface CommonCurdOperations<T> {
    getAll(): T[];
    getDetails(id:number): T;
    insert(item: T): void;
    update(item: T): void;
    delete(id: number): void;

}
class CommonRepository<T> implements CommonCurdOperations<T> {
    private _db:Array<T> = new Array<T>();
    getAll(): T[] {
        return this._db;
    }
    getDetails(id: number): T {
        return this._db[0];
    }
    insert(item: T): void {
        this._db.push(item);
    }
    update(item: T): void {
        throw new Error("Method not implemented.");
    }
    delete(id: number): void {
        throw new Error("Method not implemented.");
    }
}

const empCrud:CommonCurdOperations<Employee> = new CommonRepository<Employee>();
empCrud.insert(e1);
empCrud.insert(e2);
console.log(empCrud.getAll());
console.log(empCrud.getDetails( e1.employeeId));
console.log();

const ordCrud:CommonCurdOperations<Order> = new CommonRepository<Order>();
ordCrud.insert(o1);
ordCrud.insert(o2);
console.log(ordCrud.getAll());
console.log(ordCrud.getDetails(o1.orderId));