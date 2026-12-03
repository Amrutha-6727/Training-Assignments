console.log(`basic-math module started`);

import advanceMathModuleMessage from "./advance-math";
import { square } from "./advance-math";

export default function basicMathModuleMessage():string{
    return "I am coming from basic math module!"
}
 function addition(num1:number, num2:number):number{
    return num1+num2;
}
 function subtraction(num1:number, num2:number):number{
    return num1-num2;
}
 function multiplication(num1:number, num2:number):number{
    return num1*num2;
}
 function division(num1:number, num2:number):number{
    return num1/num2;
}

console.log(advanceMathModuleMessage());
console.log(square(67));
export{addition,subtraction,multiplication,division,square}
console.log(`basic-math module Ended`);