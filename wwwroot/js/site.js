function mostrarMensajesServidor() {
    const caja = document.getElementById("mensajesServidor");
    if (!caja) return;

    const exito = caja.dataset.exito;
    const error = caja.dataset.error;

    if (exito) {
        Swal.fire({ icon: "success", title: "¡Listo!", text: exito, timer: 2600, showConfirmButton: false });
    } else if (error) {
        Swal.fire({ icon: "error", title: "No se pudo completar", text: error });
    }
}

// Anima los datos destacados (Acerca de)
function animarContadores() {
    document.querySelectorAll(".numero").forEach(el => {
        const meta = Number(el.dataset.meta);
        const paso = Math.max(1, Math.ceil(meta / 60));
        let actual = 0;

        const intervalo = setInterval(() => {
            actual += paso;
            if (actual >= meta) {
                actual = meta;
                clearInterval(intervalo);
            }
            el.textContent = "+" + actual;
        }, 25);
    });
}

// Filtro del catálogo por categoría (las tarjetas ya vienen de la BD)
function iniciarFiltrosCatalogo() {
    const filtros = document.getElementById("filtros");
    const items = document.querySelectorAll(".item-servicio");
    if (!filtros || items.length === 0) return;

    filtros.addEventListener("click", e => {
        const boton = e.target.closest(".btn-filtro");
        if (!boton) return;

        filtros.querySelectorAll(".btn-filtro").forEach(b => b.classList.remove("active"));
        boton.classList.add("active");

        const categoria = boton.dataset.categoria;
        items.forEach(item => {
            item.classList.toggle("d-none", categoria !== "" && item.dataset.categoria !== categoria);
        });
    });
}

// El login no forma parte del AD02: solo se conserva el botón de la interfaz
function iniciarBotonLogin() {
    const boton = document.getElementById("btnLoginDemo");
    if (!boton) return;
    boton.addEventListener("click", e => {
        e.preventDefault();
        Swal.fire({
            icon: "info",
            title: "Inicio de sesión",
            text: "El inicio de sesión no forma parte de esta actividad (AD02)."
        });
    });
}

document.addEventListener("DOMContentLoaded", () => {
    mostrarMensajesServidor();
    animarContadores();
    iniciarFiltrosCatalogo();
    iniciarBotonLogin();
});