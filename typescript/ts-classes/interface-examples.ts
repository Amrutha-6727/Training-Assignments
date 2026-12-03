interface Physics{
    physicsMethod():string;
}
interface chemistry{
    chemistry():string;
}
interface Biology{
    Biology():string;
}
class Science implements Physics,chemistry,Biology{
    Biology(): string {
        throw new Error("Method not implemented.");
    }
    chemistry(): string {
        throw new Error("Method not implemented.");
    }
    physicsMethod(): string {
        throw new Error("Method not implemented.");
    }
    
}
const Physics: Physics=new Science();
Physics.physicsMethod();
/*const chemistry:chemistry=new Science();
chemistry.chemistry();
const Biology:Biology=new Science();
Biology.Biology();*/

interface product{
    productId: number;
    productName: string;
    unitPrice:number;
    isBlackList?:boolean;//optional so that implementation member is not manadatory
}
class BajajProduct implements product{
    productId: number;
    productName: string;
    unitPrice: number;
    isBlackList: boolean;

}