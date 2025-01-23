// Función general para manejar el click en los elementos de .caja
document.querySelectorAll('.caja').forEach(caja => {
    caja.addEventListener('click', function () {
        const id = this.id;
        document.querySelector('.menu').style.display = 'none';
        document.querySelectorAll('.tabla').forEach(tabla => {
            tabla.style.display = 'none';
        });
        document.querySelector(`#tabla-${id}`).style.display = 'block';
    });
});

function manejarClickEnCaja(submenuId) {
    document.querySelectorAll('.caja').forEach(caja => {
        caja.addEventListener('click', function () {
            const id = this.id;

            // Ocultar el menú principal y todos los submenús
            document.querySelector('.menu').style.display = 'none';
            document.querySelector(`#${submenuId}`).style.display = 'none';  // Oculta el submenú actual

            // Ocultar todas las tablas
            document.querySelectorAll('.tabla').forEach(tabla => {
                tabla.style.display = 'none';
            });

            // Mostrar la tabla correspondiente
            document.querySelector(`#tabla-${id}`).style.display = 'block';
        });
    });
}

function mostrarMenu() {
    
    // Recargar la página
    location.reload();
}


// Funciones para mostrar los submenús
function mostrarMenuAudio() {
    document.querySelector('.menu').style.display = 'none';
    document.querySelector('#menu-audio').style.display = 'flex';
    manejarClickEnCaja('menu-audio');  // Configurar los eventos dentro de este submenú
}

function mostrarMenuInfra() {
    document.querySelector('.menu').style.display = 'none';
    document.querySelector('#menu-Infra').style.display = 'flex';
    manejarClickEnCaja('menu-Infra');  // Configurar los eventos dentro de este submenú
}

function mostrarMenuSeguridad() {
    document.querySelector('.menu').style.display = 'none';
    document.querySelector('#menu-Seguridad').style.display = 'flex';
    manejarClickEnCaja('menu-Seguridad');  // Configurar los eventos dentro de este submenú
}

function mostrarMenuHerramientas() {
    document.querySelector('.menu').style.display = 'none';
    document.querySelector('#menu-Herramientas').style.display = 'flex';
    manejarClickEnCaja('menu-Herramientas');  // Configurar los eventos dentro de este submenú
}
