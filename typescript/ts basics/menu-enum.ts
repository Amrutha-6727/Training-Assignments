enum FoodMenu{
    Indian=1,
    Italian,
    American,
    Japanese
}
let customerfoodchoice:FoodMenu=FoodMenu.Indian
switch(+customerfoodchoice){
    case 1:
        console.log('customer made indian food choice')
        break;
    case 2:
        console.log('customer made Italin food choice')
        break;
    case 3:
        console.log('customer made American food choice')
        break;
    case 4:
        console.log('customer made Japanese food choice')
        break;
    default:
        console.log('not available in menu');
}