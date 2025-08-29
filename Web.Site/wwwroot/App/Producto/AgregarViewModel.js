function AgregarViewModel() {
    self = this;

    self.mensajeModal = ko.observable();

    self.tipoProducto = ko.observable(); 

    self.GuardarProducto = function () {

        var model = {
            TipoProducto: self.tipoProducto()
        };

        $.ajax({
            url: "/Producto/RegistrarProducto",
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
        window.location.href = "Index";
    };

}
var addVM = new AgregarViewModel();
ko.applyBindings(addVM);

$(document).ready(function () {
});