document.addEventListener("DOMContentLoaded", function () {
    cargarMenuDinamico();
});


function cargarMenuDinamico() {
    const menu = 'MENU'
    fetch(`/Inventario/ObtenerMenu?UBI=${menu}`)
        .then(response => response.json())
        .then(data => {
            const botones = document.querySelector('.botones-rapidos');
            botones.innerHTML = '';

            data.forEach(item => {
                const boton = document.createElement('button');
                boton.className = 'boton-opcion';
                boton.setAttribute('data-producto', item.TIPO);

                boton.innerHTML = `
                    <img src="${item.ICON}" alt="${item.TIPO}" />
                    <span>${item.TIPO}</span>
                `;

                botones.appendChild(boton);
            });
        })
        .catch(error => console.error('Error al cargar el menú:', error));

    const tipoModal1 = 'MODAL1'
    fetch(`/Inventario/ObtenerMenu?UBI=${tipoModal1}`)
        .then(response => response.json())
        .then(data => {
            const modal1 = document.querySelector('.herramientas');
            modal1.innerHTML = '';

            data.forEach(item => {
                const boton = document.createElement('button');
                boton.className = 'boton-opcion';
                boton.setAttribute('data-producto', item.TIPO);

                boton.innerHTML = `
                    <img src="${item.ICON}" alt="${item.TIPO}" />
                    <span>${item.TIPO}</span>
                `;

                modal1.appendChild(boton);
            });
        })
        .catch(error => console.error('Error al cargar el menú:', error));

    const tipoModal2 = 'MODAL2'
    fetch(`/Inventario/ObtenerMenu?UBI=${tipoModal2}`)
        .then(response => response.json())
        .then(data => {
            const modal2 = document.querySelector('.seguridad');
            modal2.innerHTML = '';

            data.forEach(item => {
                const boton = document.createElement('button');
                boton.className = 'boton-opcion';
                boton.setAttribute('data-producto', item.TIPO);

                boton.innerHTML = `
                    <img src="${item.ICON}" alt="${item.TIPO}" />
                    <span>${item.TIPO}</span>
                `;

                modal2.appendChild(boton);
            });
        })
        .catch(error => console.error('Error al cargar el menú:', error));

    const tipoModal3 = 'MODAL3'
    fetch(`/Inventario/ObtenerMenu?UBI=${tipoModal3}`)
        .then(response => response.json())
        .then(data => {
            const modal3 = document.querySelector('.infra');
            modal3.innerHTML = '';

            data.forEach(item => {
                const boton = document.createElement('button');
                boton.className = 'boton-opcion';
                boton.setAttribute('data-producto', item.TIPO);

                boton.innerHTML = `
                    <img src="${item.ICON}" alt="${item.TIPO}" />
                    <span>${item.TIPO}</span>
                `;

                modal3.appendChild(boton);
            });
        })
        .catch(error => console.error('Error al cargar el menú:', error));

    const tipoModal4 = 'MODAL4'
    fetch(`/Inventario/ObtenerMenu?UBI=${tipoModal4}`)
        .then(response => response.json())
        .then(data => {
            const modal4 = document.querySelector('.audio');
            modal4.innerHTML = '';

            data.forEach(item => {
                const boton = document.createElement('button');
                boton.className = 'boton-opcion';
                boton.setAttribute('data-producto', item.TIPO);

                boton.innerHTML = `
                    <img src="${item.ICON}" alt="${item.TIPO}" />
                    <span>${item.TIPO}</span>
                `;

                modal4.appendChild(boton);
            });
        })
        .catch(error => console.error('Error al cargar el menú:', error));


} 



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
    // Delegación de eventos: maneja clics en botones estáticos y dinámicos
    document.querySelector('.botones-rapidos').addEventListener('click', function (e) {
        const boton = e.target.closest('.boton-opcion'); // Detecta si se hizo clic en el botón o en sus hijos (img o span)

        if (boton) {
            const producto = boton.getAttribute('data-producto');
            if (producto) {
                window.location.href = `/Inventario/Inventario?tipo=${producto}`;
            }
        }
    });
    document.querySelector('.herramientas').addEventListener('click', function (e) {
        const boton = e.target.closest('.boton-opcion'); // Detecta si se hizo clic en el botón o en sus hijos (img o span)

        if (boton) {
            const producto = boton.getAttribute('data-producto');
            if (producto) {
                window.location.href = `/Inventario/Inventario?tipo=${producto}`;
            }
        }
    });

    document.querySelector('.seguridad').addEventListener('click', function (e) {
        const boton = e.target.closest('.boton-opcion'); // Detecta si se hizo clic en el botón o en sus hijos (img o span)

        if (boton) {
            const producto = boton.getAttribute('data-producto');
            if (producto) {
                window.location.href = `/Inventario/Inventario?tipo=${producto}`;
            }
        }
    });

    document.querySelector('.infra').addEventListener('click', function (e) {
        const boton = e.target.closest('.boton-opcion'); // Detecta si se hizo clic en el botón o en sus hijos (img o span)

        if (boton) {
            const producto = boton.getAttribute('data-producto');
            if (producto) {
                window.location.href = `/Inventario/Inventario?tipo=${producto}`;
            }
        }
    });
    document.querySelector('.audio').addEventListener('click', function (e) {
        const boton = e.target.closest('.boton-opcion'); // Detecta si se hizo clic en el botón o en sus hijos (img o span)

        if (boton) {
            const producto = boton.getAttribute('data-producto');
            if (producto) {
                window.location.href = `/Inventario/Inventario?tipo=${producto}`;
            }
        }
    });
    
});
