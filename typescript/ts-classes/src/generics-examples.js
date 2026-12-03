"use strict";
class Employee {
    employeeId;
    employeeName;
    employeecity;
    constructor(employeeId, employeeName, employeecity) {
        this.employeeId = employeeId;
        this.employeeName = employeeName;
        this.employeecity = employeecity;
    }
}
class Order {
    orderId;
    orderDate;
    requireddate;
    quantity;
    constructor(orderId, orderDate, requireddate, quantity) {
        this.orderId = orderId;
        this.orderDate = orderDate;
        this.requireddate = requireddate;
        this.quantity = quantity;
    }
}
const e1 = new Employee(1, "John Doe", "New York");
const e2 = new Employee(2, "Jane Smith", "Los Angeles");
const o1 = new Order(101, new Date(), new Date(), 5);
const o2 = new Order(102, new Date(), new Date(), 10);
class CommonRepository {
    _db = new Array();
    getAll() {
        return this._db;
    }
    getDetails(id) {
        return this._db[0];
    }
    insert(item) {
        this._db.push(item);
    }
    update(item) {
        throw new Error("Method not implemented.");
    }
    delete(id) {
        throw new Error("Method not implemented.");
    }
}
const empCrud = new CommonRepository();
empCrud.insert(e1);
empCrud.insert(e2);
console.log(empCrud.getAll());
console.log(empCrud.getDetails(e1.employeeId));
console.log();
const ordCrud = new CommonRepository();
ordCrud.insert(o1);
ordCrud.insert(o2);
console.log(ordCrud.getAll());
console.log(ordCrud.getDetails(o1.orderId));
//# sourceMappingURL=generics-examples.js.map