"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
console.log(`person module started`);
class person {
    firstName;
    lastName;
    city;
    constructor(firstName, lastName, city) {
        this.firstName = firstName;
        this.lastName = lastName;
        this.city = city;
        console.log(`Person class constructor Excuted!`);
    }
    getPersonInfo() {
        return `Person ${this.firstName} ${this.lastName} lives in city ${this.city}!`;
    }
}
exports.default = person;
console.log(`person module Ended`);
//# sourceMappingURL=person.js.map