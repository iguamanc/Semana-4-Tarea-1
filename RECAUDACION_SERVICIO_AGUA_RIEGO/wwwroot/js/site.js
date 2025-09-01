// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

const date = (params) => {

    let today = new Date();
    let day = today.getDate() + "";
    let month = (today.getMonth() + 1) + "";
    let year = today.getFullYear() + "";
    let hour = today.getHours() + "";
    let minutes = today.getMinutes() + "";
    let seconds = today.getSeconds() + "";
    let res = ""
    let format = null

    if (params) {
        if (params.format) format = params.format
        if (params.date) today = params.date
    }

    day = checkZero(day);
    month = checkZero(month);
    year = checkZero(year);
    hour = checkZero(hour);
    minutes = checkZero(minutes);
    seconds = checkZero(seconds);

    res = day + "/" + month + "/" + year + " " + hour + ":" + minutes + ":" + seconds

    function checkZero(data) {
        if (data.length == 1) {
            data = "0" + data;
        }
        return data;
    }

    switch (format) {
        case 'dd/mm/aaaa': res = day + "/" + month + "/" + year; break
        case 'dd/mm/aaaa hh:mm': res = day + "/" + month + "/" + year + " " + hour + ":" + minutes; break
        case 'dd-mm-aaaa': res = day + "-" + month + "-" + year; break

    }

    //console.log(res);

    return res

}


