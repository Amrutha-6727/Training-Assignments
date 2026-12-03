const ProductsInventory = [
    {
        productId: 1001,
        productName: "Samsung Galaxy S21",
        unitPrice:22000,
        quantity: 25,
        companyName: "Samsung",
    },
    {
        productId: 1002,
        productName: "Apple iPhone 13",
        unitPrice: 80000,   
        quantity: 15,
        companyName: "Apple",
    },
    {
        productId: 1003,
        productName: "Google Pixel 6",
        unitPrice: 50000,
        quantity: 20,
        companyName: "Google",
    },
    {
        productId: 1004,
        productName: "OnePlus 9 Pro",
        unitPrice: 60000,
        quantity: 10,
        companyName: "OnePlus",
    },
    {
        productId: 1005,
        productName: "Xiaomi Mi 11",            
        unitPrice: 30000,
        quantity: 30,
        companyName: "Xiaomi",
    },
];

function searchProducts(param: number | string) {
    const products=[...ProductsInventory];   //spread operator - unpacking the array into comma separated values
    const foundProducts = [];
    if (typeof param === "number") {
        for (const product of products) {
            if (product.quantity >= param) {
                foundProducts.push(product.productName);
            }
        }
    } else  
         {
        for (const product of products) {
            if (product.companyName === param) {
                foundProducts.push(product.productName);
            }
        }
    }
    return foundProducts;
}

console.log(searchProducts(20)); // Output: [ 'Samsung Galaxy S21', 'Google Pixel 6', 'Xiaomi Mi 11' ]
console.log(searchProducts("Apple")); // Output: [ 'Apple iPhone 13' ]