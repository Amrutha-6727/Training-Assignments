namespace Payment{
export namespace COD{
export function makePayment(orderId:number,customerId:number,amount:number):string{
    return `customer Id${customerId} has paid cash amount o INR ${amount} for an orederId-${orderId}!`
}
}
export namespace Wallet{
export function makePayment(orderId:number,customerId:number,amount:number,WalletName:string):string{
    return `customer Id${customerId} has paid cash amount o INR ${amount} for an orederId-${orderId} using wallet ${WalletName}!`
}
}
}
console.log(Payment.COD.makePayment(1,1000,1001));
console.log(Payment.Wallet.makePayment(2, 2, 1001, "Paytm"))

//export to access the namespace methods
// 1 or 2 level nesting is ok but deep nesting is not recommended

//create 2 namespace called external sales and internal sales calculate the sales net profit for with gst for external and without internal sales and print respective profit amount with rupee symbol 