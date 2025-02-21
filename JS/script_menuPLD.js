document.addEventListener('DOMContentLoaded', function () {

    
    // Card de resguardo y modal
    var cardResguardo = document.getElementById('card-resguardo');
    var modalResguardo = document.getElementById('resguardo');
    var closeModalResguardo = document.querySelector('.close3');

    // Evento para abrir el modal de resguardo
    cardResguardo.addEventListener('click', function () {
        if (gusuarioAccs_RDD.trim() === '78E73102') {
            modalResguardo.classList.add('show');

            modalResguardo.querySelectorAll('button').forEach(function (button) {
                button.onclick = function () {
                    var buttonId = this.id;

                    if (tieneAccesoBoton(buttonId)) {
                        var newWindow = window.open('', '_blank'); // Abre la ventana antes del fetch

                        fetch('/Acceso/GetReportLink', {
                            method: 'POST',
                            headers: { 'Content-Type': 'application/json' },
                            body: JSON.stringify({ buttonId: buttonId })
                        })
                            .then(response => response.json())
                            .then(data => {
                                if (data.success) {
                                    if (newWindow) { // Verifica si la ventana sigue abierta
                                        newWindow.document.write(`
                                        <html>
                                            <head>
                                                <title>Reporte</title>
                                                <link rel="icon" type="image/png" href="https://web.alden.mx/Imagenes/AldenIcono.png">
                                            </head>
                                            <body>
                                                <iframe src="${data.url}" width="100%" height="100%" frameborder="0"></iframe>
                                            </body>
                                        </html>
                                    `);
                                    }
                                } else {
                                    alert(data.message || 'No se pudo obtener el enlace.');
                                    if (newWindow) newWindow.close();
                                }
                            })
                            .catch(error => {
                                console.error('Error:', error);
                                if (newWindow) newWindow.close();
                                alert('Ocurrió un error al comunicarse con el servidor.');
                            });
                    } else {
                        alert('No tienes acceso a este reporte.');
                    }
                };
            });
        } else {
            alert('No tienes acceso al resguardo.');
        }
    });

    // Cerrar modal al hacer clic en el botón de cierre
    closeModalResguardo.addEventListener('click', function () {
        modalResguardo.classList.remove('show');
    });

    // Función para validar acceso a botones específicos
    function tieneAccesoBoton(buttonId) {
        return true; // Aquí puedes personalizar la lógica de acceso si es necesario
    }

    // Evento para abrir el enlace de prevención
    document.getElementById('card-prevencion').addEventListener('click', function () {
        if (gusuarioAccs_PRE_PLD.trim() === '78E73102') {
            var newWindow = window.open('', '_blank'); // Abre la ventana antes del fetch

            fetch('/Acceso/GetReportLink', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ buttonId: 'prevencion' }) // ID específico para este caso
            })
                .then(response => response.json())
                .then(data => {
                    if (data.success) {
                        if (newWindow) { // Verifica si la ventana sigue abierta
                            newWindow.document.write(`
                    <html>
                        <head>
                            <title>Reporte</title>
                            <link rel="icon" type="image/png" href="https://web.alden.mx/Imagenes/AldenIcono.png">
                        </head>
                        <body>
                            <iframe src="${data.url}" width="100%" height="100%" frameborder="0"></iframe>
                        </body>
                    </html>
                `);
                        }
                    } else {
                        alert(data.message || 'No se pudo obtener el enlace.');
                        if (newWindow) newWindow.close();
                    }
                })
                .catch(error => {
                    console.error('Error:', error);
                    if (newWindow) newWindow.close();
                    alert('Ocurrió un error al comunicarse con el servidor.');
                });
        } else {
            alert('No tienes acceso a la prevención.');
        }
    });


    // Cerrar modal al hacer clic fuera de él
    window.onclick = function (event) {
        if (event.target === modalResguardo) {
            modalResguardo.classList.remove('show');
        }
    };
});


// Evento para redirigir a Listas Negras
document.addEventListener('DOMContentLoaded', function () {
    var listNegrasCard = document.getElementById('card-listNegras');

    listNegrasCard.addEventListener('click', function () {
        if (gusuarioAccs_LIST_NEGRAS.trim() === '78E73102') { // Verifica el acceso
            window.location.href = '/Acceso/ListasNegras'; // Redirección a la acción ListasNegras en el controlador Acceso
        } else {
            alert('No tienes acceso a Listas Negras.');
        }
    });
});






document.addEventListener("DOMContentLoaded", function () {
    function addHoverEffect(buttonsSelector) {
        const buttons = document.querySelectorAll(buttonsSelector);

        buttons.forEach(button => {
            const img = button.querySelector("img");
            const originalSrc = img.getAttribute('src');
            const hoverSrc = img.dataset.hover;

            if (hoverSrc) {
                // Precargar imagen de hover para botones
                const preloadedImg = new Image();
                preloadedImg.src = hoverSrc;
            }

            button.addEventListener("mouseover", () => {
                if (hoverSrc) {
                    img.setAttribute('src', hoverSrc + "?t=" + new Date().getTime());
                    button.style.color = "white"; // Cambia el color del texto a blanco
                    button.style.backgroundColor = "#023E5C"; // Cambia el fondo a #023E5C
                }
            });

            button.addEventListener("mouseout", () => {
                img.setAttribute('src', originalSrc + "?t=" + new Date().getTime());
                button.style.color = "black"; // Restaura el color del texto a negro
                button.style.backgroundColor = "white"; // Restaura el fondo a blanco
            });
        });
    }

    // Aplicar efecto de hover a los botones dentro del modal "resguardo"
    addHoverEffect("#resguardo button");
});
