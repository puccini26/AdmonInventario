function AgregarViewModel() {
    self = this;

    self.mensajeModal = ko.observable();

    self.nombreProducto = ko.observable();
    self.descripcion = ko.observable();
    self.fechaVencimiento = ko.observable();
    self.selectedTipo = ko.observable()
    self.listaTipoProductos = ko.observableArray();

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

    self.GuardarDetalleProducto = function () {
        
        var model = {
            Id: 0,
            NombreProducto: self.nombreProducto(),
            Descripcion: self.descripcion(),
            FechaCreacion: new Date(),
            fechaVencimiento: self.fechaVencimiento(),
            ProductoId: addVM.selectedTipo().Id,
            fechaS: self.fechaVencimiento(),
        };

        $.ajax({
            url: "/DetalleProducto/RegistrarDetalleProducto",
            type: 'POST',
            dataType: 'json',
            data: model,
            success: function (data) {
                if (data) {
                    $("#mdlInfo").modal("show");
                    self.mensajeModal("El registro se guardo de forma correcta");

                } else {
                    $("#mdlInfo").modal("show");
                    self.mensajeModal("El registro no pudo guardar");
                }
            },
            error: function () {
                console.log("En este momento no podemos realizar esta accion intentalo mas tarde.");
            }
        }); 
    };

    self.cerrarModal = function (data, idR) {
        window.location.href = "/Producto";
    };

}
var addVM = new AgregarViewModel();
ko.applyBindings(addVM);

$(document).ready(function () {
    $("#datepicker").datepicker();
    addVM.obtenerTipoProductos();
});