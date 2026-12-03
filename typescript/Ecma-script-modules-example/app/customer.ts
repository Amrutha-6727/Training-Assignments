console.log(`customer module started`);
import person from "./person";
export default class customer extends person{
//class customer extends person{
    constructor(fname:string, lname:string, city:string) {
        super(fname,lname,city);
        console.log('customer class constructor excuted!')
    }
}

// single Pattern 
//export default new customer("No name","no name","no city");
console.log(`customer module Ended`);