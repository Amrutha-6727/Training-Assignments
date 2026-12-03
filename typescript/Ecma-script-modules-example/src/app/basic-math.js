"use strict";
var __importDefault = (this && this.__importDefault) || function (mod) {
    return (mod && mod.__esModule) ? mod : { "default": mod };
};
Object.defineProperty(exports, "__esModule", { value: true });
exports.square = void 0;
exports.default = basicMathModuleMessage;
exports.addition = addition;
exports.subtraction = subtraction;
exports.multiplication = multiplication;
exports.division = division;
console.log(`basic-math module started`);
const advance_math_1 = __importDefault(require("./advance-math"));
const advance_math_2 = require("./advance-math");
Object.defineProperty(exports, "square", { enumerable: true, get: function () { return advance_math_2.square; } });
function basicMathModuleMessage() {
    return "I am coming from basic math module!";
}
function addition(num1, num2) {
    return num1 + num2;
}
function subtraction(num1, num2) {
    return num1 - num2;
}
function multiplication(num1, num2) {
    return num1 * num2;
}
function division(num1, num2) {
    return num1 / num2;
}
console.log((0, advance_math_1.default)());
console.log((0, advance_math_2.square)(67));
console.log(`basic-math module Ended`);
//# sourceMappingURL=basic-math.js.map