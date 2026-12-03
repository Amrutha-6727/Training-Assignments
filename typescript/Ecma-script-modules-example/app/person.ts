console.log(`person module started`);
export default abstract class person{  
  constructor(public firstName: string , public lastName:string,public city :string) {
       console.log(`Person class constructor Excuted!`);
        
    }
    getPersonInfo():string{
        return `Person ${this.firstName} ${this.lastName} lives in city ${this.city}!`;
    }
}
console.log(`person module Ended`);