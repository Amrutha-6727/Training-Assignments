"use strict";
//how to write classes in typescript
/*class Person{
    constructor(fname?: string, lname?: string, city?: string){
        this.firstName = fname;
        this.lastName = lname;
        this.city = city;
    }
    firstName: string | undefined;
    lastName: string | undefined;
    city: string | undefined;
    getPersonInfo(): string{
        return `My name is ${this.firstName} ${this.lastName} and I live in ${this.city}`;
    }
}

const person:Person = new Person("Alisha", "Khan", "New York");
// person.firstName ="Alisha";
// person.lastName = "Khan";
// person.city = "New York";
console.log(person.getPersonInfo());
*/
/*class Person{
    constructor(public fname?: string, public lname?: string, public city?: string){
        
    }
    private _address:string;
    get address():string{
        return this._address;
    }
    set address(value: string){
        console.log(`address setter is excuted`)
        this._address=value;
    }
    getPersonInfo(): string{
        return `My name is ${this.fname} ${this.lname} and I live in ${this.city}`;
    }
}
*/
class Counter {
    static Count = 1;
    static increamentCounter() {
        return this.Count++;
    }
}
console.log(Counter.increamentCounter());
const counter = new Counter();
//# sourceMappingURL=class-examples.js.map