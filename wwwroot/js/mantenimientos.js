document.addEventListener("DOMContentLoaded", () => {
    const formularioMantenimiento = document.getElementById("formMantenimiento");
    const modoVehiculo = document.querySelectorAll('input[name="RegistrarVehiculoNuevo"]');
    const seleccionVehiculo = document.getElementById("seleccionVehiculoExistente");
    const formularioVehiculoNuevo = document.getElementById("formularioVehiculoNuevo");
    const campoVehiculoExistente = document.getElementById("IdVehiculo");

    function actualizarModoVehiculo() {
        if (!seleccionVehiculo || !formularioVehiculoNuevo || !campoVehiculoExistente) return;
        const opcionSeleccionada = document.querySelector('input[name="RegistrarVehiculoNuevo"]:checked');
        const registrarNuevo = opcionSeleccionada?.value.toLowerCase() === "true";
        seleccionVehiculo.hidden = registrarNuevo;
        formularioVehiculoNuevo.hidden = !registrarNuevo;
        campoVehiculoExistente.disabled = registrarNuevo;
        campoVehiculoExistente.required = !registrarNuevo;
        formularioVehiculoNuevo.querySelectorAll("input").forEach(campo => {
            campo.disabled = !registrarNuevo;
            campo.required = registrarNuevo;
        });
    }

    if (formularioMantenimiento && modoVehiculo.length > 0) {
        modoVehiculo.forEach(opcion => opcion.addEventListener("change", actualizarModoVehiculo));
        actualizarModoVehiculo();
    }

    // Confirmar antes de eliminar (la eliminación real la hace el servidor)
    document.querySelectorAll(".form-eliminar").forEach(form => {
        form.addEventListener("submit", evento => {
            evento.preventDefault();
            Swal.fire({
                icon: "warning",
                title: "¿Eliminar mantenimiento?",
                text: `Se eliminará ${form.dataset.descripcion}. Esta acción no se puede deshacer.`,
                showCancelButton: true,
                confirmButtonText: "Sí, eliminar",
                cancelButtonText: "Cancelar",
                confirmButtonColor: "#dc3545"
            }).then(resultado => {
                if (resultado.isConfirmed) form.submit();   // submit() no vuelve a disparar este evento
            });
        });
    });

    // Cambiar el estado al elegir otra opción del select
    document.querySelectorAll(".select-estado-auto").forEach(select => {
        select.addEventListener("change", () => select.form.submit());
    });

    // Si el servidor devolvió errores, enfoca el primer campo con error
    const primerError = document.querySelector("#formMantenimiento .is-invalid");
    if (primerError) primerError.focus();
});