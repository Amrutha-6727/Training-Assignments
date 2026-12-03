"use strict";
var __importDefault = (this && this.__importDefault) || function (mod) {
    return (mod && mod.__esModule) ? mod : { "default": mod };
};
Object.defineProperty(exports, "__esModule", { value: true });
console.log(`customer module started`);
const person_1 = __importDefault(require("./person"));
class customer extends person_1.default {
    //class customer extends person{
    constructor(fname, lname, city) {
        super(fname, lname, city);
        console.log('customer class constructor excuted!');
    }
}
exports.default = customer;
// single Pattern 
//export default new customer("No name","no name","no city");
console.log(`customer module Ended`);
//# sourceMappingURL=customer.js.map