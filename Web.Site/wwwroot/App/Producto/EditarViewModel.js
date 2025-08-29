function EditViewModel() {
    self = this;

    self.mensajeModal = ko.observable();

    self.id = ko.observable();
    self.tipoProducto = ko.observable();

    self.obtenerAutorPorId = function () {

        var id = GetParam("Id");

        $.ajax({
            url: "/Producto/ObtenerProductoPorId?Id=" + id,
            type: 'GET',
            success: function (data) {
                var result = JSON.parse(data);
                self.id(result.Id);
                self.tipoProducto(result.TipoProducto);
            },
            error: function (jqXhr, textStatus, errorThrown) {
                $(".s-err").text("En este momento no podemos realizar esta accion intentalo mas tarde.");
            }
        });
    };

    self.GuardarProducto = function () {

        var model = {
            Id: self.id(),
            TipoProducto: self.tipoProducto()
        };

        $.ajax({
            url: "/Producto/EditarProducto",
            type: 'POST',
            dataType: 'json',
            data: model,
            success: function (data) {
                if (data) {
                    $("#mdlInfo").modal("show");
                    self.mensajeModal("La edicion del registro se realizo de forma correcta.");

                } else {
                    $("#mdlInfo").modal("show");
                    self.mensajeModal("El registro no pudo actualizar.");
                }
            },
            error: function () {
                console.log("En este momento no podemos realizar esta accion intentalo mas tarde.");
            }
        });
    };

    self.cerrarModal = function (data, idR) {
        window.location.href = "Index";
    };

}
var editVM = new EditViewModel();
ko.applyBindings(editVM);

$(document).ready(function () {
    editVM.obtenerAutorPorId();
});