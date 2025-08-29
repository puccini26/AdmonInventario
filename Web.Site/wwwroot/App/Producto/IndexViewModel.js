function IndexViewModel() {
    self = this;

    self.mensajeModal = ko.observableArray();
    self.listaProductos = ko.observableArray();
    self.listaTipoProductos = ko.observableArray();

    //SECCION DE TIPO DE PRODUCTOS//

    self.obtenerTipoProductos = function () {
        $.ajax({
            url: "/Producto/ObtenerProductos",
            type: 'GET',
            success: function (data) {

                var result = JSON.parse(data);
                self.listaTipoProductos(result);
            },
            error: function (jqXhr, textStatus, errorThrown) {
                $(".s-err").text("En este momento no podemos realizar esta accion intentalo mas tarde.");
            }
        });
    };

    self.eliminarTipoProducto = function (data, idR) {

        $.ajax({
            url: '/Producto/EliminarProducto?id=' + data,
            type: 'POST',
            dataType: 'json',
            contentType: "application/json",
            success: function (dataJ) {
                if (dataJ != "Error") {
                    $("#mdlInfo").modal("show");
                    self.mensajeModal("El registro se elimino de forma correcta");

                } else {
                    $("#mdlInfo").modal("show");
                    self.mensajeModal("El registro no pudo eliminar, puede que el tipo de producto tenga asignados varios productos");
                }
            },
            error: function () {
                console.log("En este momento no podemos realizar esta accion intentalo mas tarde.");
            }
        });

    };

    self.editarTipoProducto = function (data, idR) {
        window.location.href = "/Producto/Edit?Id=" + data;
    };

    //SECCION DE TIPO DE PRODUCTOS//

    //SECCION DE PRODUCTOS//

    self.obtenerProductos = function () {
        $.ajax({
            url: "/Producto/ObtenerDetalleProducto",
            type: 'GET',
            success: function (data) {

                var result = JSON.parse(data);
                self.listaProductos(result);
            },
            error: function (jqXhr, textStatus, errorThrown) {
                $(".s-err").text("En este momento no podemos realizar esta accion intentalo mas tarde.");
            }
        });
    };

    self.eliminarProducto = function (data, idR) {

        $.ajax({
            url: '/Producto/EliminarDetalleProducto?id=' + data,
            type: 'POST',
            dataType: 'json',
            contentType: "application/json",
            success: function (dataJ) {
                if (dataJ != "Error") {
                    $("#mdlInfo").modal("show");
                    self.mensajeModal("El registro se elimino de forma correcta");

                } else {
                    $("#mdlInfo").modal("show");
                    self.mensajeModal("El registro no pudo eliminar, puede que el tipo de producto tenga asignados varios productos");
                }
            },
            error: function () {
                console.log("En este momento no podemos realizar esta accion intentalo mas tarde.");
            }
        });

    };

    self.editarProducto = function (data, idR) {
        window.location.href = "/Producto/Edit?Id=" + data;
    };

    //SECCION DE PRODUCTOS//


    self.cerrarModal = function (data, idR) {
        $("#mdlInfo").modal("hide");
        self.obtenerTipoProductos();
        self.obtenerProductos();
    };

   
}
var indexVM = new IndexViewModel();
ko.applyBindings(indexVM);

$(document).ready(function () {
    moment().format();
    indexVM.obtenerTipoProductos();
    indexVM.obtenerProductos();
});