class Geo {
    lat: string;
    lng: string;

    constructor(lat: string, lng: string) {
        this.lat = lat;
        this.lng = lng;
    }
}
// Create object
let geo1 = new Geo("-37.3159", "81.1496");

console.log(geo1.lat);
console.log(geo1.lng);