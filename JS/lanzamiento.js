// CUENTA REGRESIVA (9 de junio a las 09:00 AM)
const tiempoObjetivo = new Date('2025-06-09T09:00:00').getTime();
const contador = document.getElementById("contador");
const btnEntrar = document.getElementById("btnEntrar");

const intervalo = setInterval(() => {
    const ahora = new Date().getTime();
    const diferencia = tiempoObjetivo - ahora;

    if (diferencia <= 0) {
        clearInterval(intervalo);
        contador.textContent = "¡Listo, Comenzamos!";
        btnEntrar.disabled = false;

        // Acción al hacer clic: redireccionar
        btnEntrar.addEventListener("click", () => {
            window.location.href = "https://web.alden.mx/";
        });
    } else {
        const dias = Math.floor(diferencia / (1000 * 60 * 60 * 24));
        const horas = Math.floor((diferencia % (1000 * 60 * 60 * 24)) / (1000 * 60 * 60));
        const minutos = Math.floor((diferencia % (1000 * 60 * 60)) / (1000 * 60));
        const segundos = Math.floor((diferencia % (1000 * 60)) / 1000);

        contador.textContent = `${dias}d ${horas}h ${minutos}m ${segundos}s`;
    }
}, 1000);




function agregarOutlookCalendar() {
    const titulo = encodeURIComponent("Presentación de plataforma 'Mundo Alden'");
    const descripcion = encodeURIComponent("Únete a la presentación oficial de la plataforma Mundo Alden.");
    const ubicacion = encodeURIComponent("Sucursal Alden México");

    const startDate = "2025-06-09T09:00:00-06:00";
    const endDate = "2025-06-09T10:00:00-06:00";

    // Este enlace funciona bien tanto en escritorio como en móvil (abre Outlook si está asociado)
    const url = `https://outlook.office.com/calendar/0/deeplink/compose?path=/calendar/action/compose&subject=${titulo}&body=${descripcion}&location=${ubicacion}&startdt=${startDate}&enddt=${endDate}`;

    // Abrir en misma ventana si es móvil, o nueva si es escritorio
    const esMovil = /iPhone|iPad|iPod|Android/i.test(navigator.userAgent);
    if (esMovil) {
        window.location.href = url;
    } else {
        window.open(url, "_blank");
    }
}







function agregarGoogleCalendar() {
    const titulo = encodeURIComponent('Presentación de plataforma "Mundo Alden"');
    const descripcion = encodeURIComponent('Únete a la presentación oficial de la plataforma Mundo Alden.');
    const ubicacion = encodeURIComponent('Sucursal Alden México');
    const startDate = '20250609T090000'; // Hora local sin Z al final
    const endDate = '20250609T100000';

    const url = `https://www.google.com/calendar/render?action=TEMPLATE&text=${titulo}&dates=${startDate}/${endDate}&details=${descripcion}&location=${ubicacion}&ctz=America/Mexico_City`;
    window.open(url, "_blank");
}







document.addEventListener('DOMContentLoaded', function () {
    const btnOpen = document.getElementById('btnSolicitarUnirse');
    const modal = document.getElementById('modalUnirse');
    const btnClose = document.querySelector('.close-modal');
    const btnEnviar = document.getElementById('enviarSolicitud');
    const mensaje = document.getElementById('mensajeConfirmacion');

    btnOpen.addEventListener('click', () => {
        modal.style.display = 'flex';
    });

    btnClose.addEventListener('click', () => {
        modal.style.display = 'none';
    });

    // Transforma a mayúsculas reales en input sin afectar placeholder
    document.getElementById('nombreUsuario').addEventListener('input', function () {
        this.value = this.value.toUpperCase();
    });
    document.getElementById('puestoUsuario').addEventListener('input', function () {
        this.value = this.value.toUpperCase();
    });

    btnEnviar.addEventListener('click', () => {
        const numEmpleado = document.getElementById('numEmpleado').value.trim();
        const nombre = document.getElementById('nombreUsuario').value.trim();
        const sucursal = document.getElementById('sucursalUsuario').value.trim();
        const correo = document.getElementById('correoUsuario').value.trim();
        const puesto = document.getElementById('puestoUsuario').value.trim();

        if (!numEmpleado || !nombre || !sucursal || !correo || !puesto) {
            alert('Por favor completa todos los campos.');
            return;
        }

        // Envía los datos por AJAX (fetch POST) al controlador
        fetch('/Acceso/RegistrarSolicitud', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({
                NumEmpleado: numEmpleado,
                Nombre: nombre,
                Sucursal: sucursal,
                Correo: correo,
                Puesto: puesto
            })
        })
            .then(response => {
                if (!response.ok) {
                    throw new Error('Error al enviar la solicitud.');
                }
                return response.json();
            })
            .then(data => {
                if (data.exito) {
                    let mensajeHTML = `
                        <div style="padding: 20px; background-color: #d4edda; color: #155724; border-radius: 10px; text-align: center; box-shadow: 0 2px 6px rgba(0,0,0,0.2);">
                            <h2 style="margin: 0;">✅ Registro Completo</h2>
                            ${data.insertUsuarios3 && data.insertLanzamiento ? '<small style="display: block; margin-top: 5px; color: #6c757d;">(2/2)</small>' : '<small style="display: block; margin-top: 5px; color: #6c757d;">(1/2)</small>'}
                        </div>
                    `;
                    mensaje.innerHTML = mensajeHTML;
                    mensaje.style.display = 'block';

                    setTimeout(() => {
                        modal.style.display = 'none';
                        mensaje.style.display = 'none';
                        document.getElementById('numEmpleado').value = '';
                        document.getElementById('nombreUsuario').value = '';
                        document.getElementById('sucursalUsuario').value = '';
                        document.getElementById('correoUsuario').value = '';
                        document.getElementById('puestoUsuario').value = '';
                    }, 3000);
                } else {
                    let mensajeHTML = `
                        <div style="padding: 20px; background-color: #d1ecf1; color: black; border-radius: 10px; text-align: center; box-shadow: 0 2px 6px rgba(0,0,0,0.2);">
                            <h2 style="margin: 0;">ℹ️ Aviso</h2>
                            <p style="margin-top: 10px;">${data.mensaje}</p>
                        </div>
                    `;
                    mensaje.innerHTML = mensajeHTML;
                    mensaje.style.display = 'block';

                    setTimeout(() => {
                        mensaje.style.display = 'none';
                    }, 4000);
                }
            })

    });

    window.addEventListener('click', (e) => {
        if (e.target === modal) {
            modal.style.display = 'none';
        }
    });
});







