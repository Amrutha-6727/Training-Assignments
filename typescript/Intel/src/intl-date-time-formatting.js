"use strict";
function formattingDateTime(date, locale) {
    return Intl.DateTimeFormat(locale, {
        weekday: 'long',
        day: '2-digit',
        month: 'long',
        year: 'numeric',
        hour: '2-digit',
        minute: '2-digit'
    }).format(date);
}
console.log(formattingDateTime(new Date(), 'hi-IN'));
function currencyformatter(value, locale = 'en-IN', symbol = 'INR') {
    return Intl.NumberFormat(locale, {
        currency: symbol,
        style: 'currency',
        maximumFractionDigits: 2,
        minimumFractionDigits: 2
    }).format(value);
}
console.log(currencyformatter(1200, 'en-Uk', 'GBP'));
//# sourceMappingURL=intl-date-time-formatting.js.map