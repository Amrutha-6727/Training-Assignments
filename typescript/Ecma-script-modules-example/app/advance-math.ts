console.log(`advance-math module started`);
export default function advanceMathModuleMessage():string{
    return "coming from advance math"
}
export  function square(num: number):number{
    return num*num;
}
function squareroot(num:number):number{
    return Math.sqrt(num);
}
console.log(`advance-math module Ended`);