/*function add(a){
    return a+500;
}
function add(a,b){
    return a+b;
}
function add(a,b,c){
    return a+b+c;
}
console.log(add(500));
console.log(add(500,1000));
console.log(add(500,1000,1500));*/
var employee={
    employeeId:2738,
    employeeName:'manish sharma',
    department:'It',
    city:'Banglore',
    getEmployeeDetails:function(){
        setTimeout(function(){
            console.log(this.employeeId+ ' '+this.employeeName+' '+this.department+' '+this.city);
        }.bind(this),2000)
    }
}
employee.getEmployeeDetails();

//arrow function can solve this o window object
const square=(num: number): number=>num*num;
console.log('square of 24 is ${24}');
const bajaj=(cog)