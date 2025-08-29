function GetParam(param) {
    let queryString = window.location.search;
    let urlParams = new URLSearchParams(queryString);
    let product = urlParams.get(param);

    return product;
}