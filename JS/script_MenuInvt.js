// Función para abrir un modal
function abrirModal(modalId) {
    const modal = document.getElementById(modalId);
    modal.style.display = 'flex';
}

// Función para cerrar un modal
function cerrarModal(modalId) {
    const modal = document.getElementById(modalId);
    modal.style.display = 'none';
}

// Cerrar modales al hacer clic fuera de ellos
window.onclick = function (event) {
    if (event.target.classList.contains('modal')) {
        event.target.style.display = 'none';
    }
};


document.addEventListener('DOMContentLoaded', function () {

    const botones = document.querySelectorAll('[data-producto]');

    botones.forEach(boton => {
        boton.addEventListener('click', function () {

            const producto = this.getAttribute('data-producto');

            if (producto) {
                window.location.href = `/Inventario/invent_${producto}`;
            }
        });
    });
});