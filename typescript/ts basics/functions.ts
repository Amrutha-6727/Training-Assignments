function  addition(a: number,b:number):number{
    return a+b;
}
console.log(addition(100,200))

/*function salesNetProfit(cogs:number,expense:number,actualSales:number,gstPercent:number):number{
    let gstamount=(actualSales*gstPercent)/100;
    return actualSales-(cogs+expense+gstamount);
}
console.log(`bajaj sales net profit is INR ${salesNetProfit(12000,13000,15000,18)}/-`);
*/
/*function salesNetProfit(cogs:number,expense:number=18000,actualSales:number,gstPercent:number):number{
    let gstamount=(actualSales*gstPercent)/100;
    return actualSales-(cogs+expense+gstamount);
}
console.log(`bajaj sales net profit is INR ${salesNetProfit(12000,undefined,15000,18)}/-`);*/
//deault parameter without undefine so that that changed value can be taken
function salesNetProfit(cogs:number,expense:number=1000,actualSales:number,gstPercent:number):number{
    let gstamount=(actualSales*gstPercent)/100;
    return actualSales-(cogs+expense+gstamount);
}
console.log(`bajaj sales net profit is INR ${salesNetProfit(12000,13000,15000,18)}/-`);
//optional parameter
/*
function salesNetProfit(cogs:number,expense:number,actualSales:number,gstPercent?: number):number{
    gstPercent=gstPercent??0;
    let gstamount=(actualSales*gstPercent)/100;
    return actualSales-(cogs+expense+gstamount);
}
console.log(`bajaj sales net profit is INR ${salesNetProfit(12000,13000,15000,18)}/-`);*/
//function printBajajoffices(country)

const square=(num: number): number=>num*num;
console.log('square of 24 is ${24}');
