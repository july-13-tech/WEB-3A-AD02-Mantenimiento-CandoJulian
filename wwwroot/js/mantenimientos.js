document.addEventListener("DOMContentLoaded", () => {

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