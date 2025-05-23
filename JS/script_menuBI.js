
document.addEventListener('DOMContentLoaded', function () {

    var puntualidadCard = document.querySelector('.current--card');
    var modal3 = document.getElementById('administracion');
    var span3 = document.getElementsByClassName('close3')[0];

    var comercialtag = document.querySelector('.next--card');
    var comercial = document.getElementById('comercial');
    var spanCo = document.getElementsByClassName('spanCo')[0];

    var sistemas = document.querySelector('.next2--card');
    var TI = document.getElementById('sistemas');
    var spanTI = document.getElementsByClassName('spanTI')[0];

    puntualidadCard.addEventListener('click', function () {
        if (gusuarioAccs_ReAdm.trim() === '78E73102') { // Elimina espacios extra por si acaso
            modal3.classList.add('show');

            modal3.querySelectorAll('button').forEach(function (button) {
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
            alert('No tienes acceso a la administración.');
        }
    });


    // Función para verificar si el usuario tiene acceso al botón presionado
    function tieneAccesoBoton(buttonId) {
        switch (buttonId) {
            case 'RCM':
                return gusuarioRCM === '78E73102';
            case 'RCD':
                return gusuarioRCD === '78E73102';
            case 'ERI':
                return gusuarioERI === '78E73102';
            case 'ERH':
                return gusuarioERH === '78E73102';
            case 'AVG':
                return gusuarioAVG === '78E73102';
            case 'GP':
                return gusuarioGP === '78E73102';
            case 'CxCDA':
                return gusuarioCxCDA === '78E73102';
            
            case 'CxCC':
                return gusuarioCxCC === '78E73102';
            case 'CxPDA':
                return gusuarioCxPDA === '78E73102';
            case 'PPS':
                return gusuarioPPS === '78E73102';
            
            
            default:
                return false;
        }
    }

    // Cerrar el modal de administración con el botón de cierre
    span3.onclick = function () {
        modal3.classList.remove('show');
    };

    // Mostrar el modal de comercial
    comercialtag.addEventListener('click', function () {
        if (gusuarioAccs_ReCom === '78E73102') {
            comercial.classList.add('show');

            comercial.querySelectorAll('button').forEach(function (button) {
                button.onclick = function () {
                    var buttonId = this.id;
                    console.log('Botón clickeado:', buttonId);

                    // Validación de acceso dinámico por botón en Comercial
                    if (tieneAccesoBotonComercial(buttonId)) {
                        var newWindow = window.open('', '_blank'); // Abre la ventana antes del fetch
                        console.log('Ventana emergente abierta:', newWindow);

                        fetch('/Acceso/GetReportLink', {
                            method: 'POST',
                            headers: { 'Content-Type': 'application/json' },
                            body: JSON.stringify({ buttonId: buttonId })
                        })
                            .then(response => response.json())
                            .then(data => {
                                console.log('Respuesta del servidor:', data);
                                if (data.success) {
                                    if (newWindow) { // Verifica que la ventana sigue abierta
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
                                    alert(data.message || 'Ocurrió un error al obtener el enlace.');
                                    if (newWindow) newWindow.close();
                                }
                            })
                            .catch(error => {
                                console.error('Error en fetch:', error);
                                if (newWindow) newWindow.close();
                                alert('Ocurrió un error al comunicarse con el servidor.');
                            });
                    } else {
                        alert('No tienes acceso a este reporte.');
                    }
                };
            });
        } else {
            alert('No tienes acceso a la sección Comercial.');
        }
    });


    // Función para verificar si el usuario tiene acceso al botón presionado en Comercial
    function tieneAccesoBotonComercial(buttonId) {
        switch (buttonId) {
            case 'RM':
                return gusuarioRM === '78E73102';
            case 'IDA':
                return gusuarioIDA === '78E73102';
            case 'IDF':
                return gusuarioIDF === '78E73102';
            case 'DG':
                return gusuarioDG === '78E73102';
            default:
                return false;
        }
    }


    // Cerrar el modal de comercial con el botón de cierre
    spanCo.onclick = function () {
        comercial.classList.remove('show');
    };

    // Categoria 'Gestion Humana'
    const previousCard = document.querySelector('.previous--card');

    // Agregar evento click a la carta seleccionada
    if (previousCard) {
        previousCard.addEventListener('click', function () {
            const buttonId = this.id;
            console.log('Botón clickeado:', buttonId);

            // Condición: solo proceder si el ID es "NMA" y el usuario tiene acceso
            if (buttonId === 'NMA' && gusuarioAccs_ReGes === '78E73102') {
                var newWindow = window.open('', '_blank'); // Abre la ventana antes del fetch
                console.log('Ventana emergente abierta:', newWindow);

                fetch('/Acceso/GetReportLink', {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify({ buttonId: buttonId })
                })
                    .then(response => response.json())
                    .then(data => {
                        console.log('Respuesta del servidor:', data);
                        if (data.success) {
                            if (newWindow) { // Verifica que la ventana sigue abierta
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
                        console.error('Error en fetch:', error);
                        if (newWindow) newWindow.close();
                        alert('Error al comunicarse con el servidor.');
                    });
            } else {
                alert('No tienes acceso.');
            }
        });
    }


    
    // Mostrar el modal de Sistemas
    sistemas.addEventListener('click', function () {
        if (gusuarioAccs_ReTI === '78E73102') {
            TI.classList.add('show');

            TI.querySelectorAll('button').forEach(function (button) {
                button.onclick = function () {
                    var buttonId = this.id;
                    console.log('Botón clickeado:', buttonId);

                    // Validación de acceso dinámico por botón en Sistemas
                    if (tieneAccesoBotonSistemas(buttonId)) {
                        var newWindow = window.open('', '_blank'); // Abre la ventana antes del fetch
                        console.log('Ventana emergente abierta:', newWindow);

                        fetch('/Acceso/GetReportLink', {
                            method: 'POST',
                            headers: { 'Content-Type': 'application/json' },
                            body: JSON.stringify({ buttonId: buttonId })
                        })
                            .then(response => response.json())
                            .then(data => {
                                console.log('Respuesta del servidor:', data);
                                if (data.success) {
                                    if (newWindow) { // Verifica que la ventana sigue abierta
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
                                    alert(data.message || 'Ocurrió un error al obtener el enlace.');
                                    if (newWindow) newWindow.close();
                                }
                            })
                            .catch(error => {
                                console.error('Error en fetch:', error);
                                if (newWindow) newWindow.close();
                                alert('Ocurrió un error al comunicarse con el servidor.');
                            });
                    } else {
                        alert('No tienes acceso a este reporte.');
                    }
                };
            });
        } else {
            alert('No tienes acceso a la sección Sistemas.');
        }
    });


    // Función para verificar si el usuario tiene acceso al botón presionado en Sistemas
    function tieneAccesoBotonSistemas(buttonId) {
        switch (buttonId) {
            case 'PAI':
                return gusuarioPAI === '78E73102';
            case 'II':
                return gusuarioII === '78E73102';
            case 'IPA':
                return gusuarioIPA === '78E73102';
            case 'LIC':
                return gusuarioLIC === '78E73102';
            case 'LTC':
                return gusuarioLTC === '78E73102';
            case 'PLNN':
                return gusuarioPLNN === '78E73102';
            default:
                return false;
        }
    }

    // Cerrar el modal de Sistemas con el botón de cierre
    spanTI.onclick = function () {
        TI.classList.remove('show');
    };

    // Cerrar los modales si se hace clic fuera de ellos
    window.onclick = function (event) {
        var modals = [modal3, comercial, TI];

        modals.forEach(function (modal) {
            if (event.target === modal) {
                modal.classList.remove('show');
            }
        });
    };








    const cards = document.querySelectorAll('.card');

    // Precargar las imágenes de hover
    cards.forEach(card => {
        const img = card.querySelector("img");
        const hoverSrc = img.getAttribute("data-hover");

        if (hoverSrc) {
            const preloadedImg = new Image();
            preloadedImg.src = hoverSrc;
        }
    });

    // Agregar efectos de hover a las tarjetas
    cards.forEach(card => {
        const img = card.querySelector('img');
        const originalSrc = img.src;
        const hoverSrc = img.getAttribute('data-hover');

        card.addEventListener('mouseenter', () => {
            if (hoverSrc) {
                img.src = hoverSrc + "?t=" + new Date().getTime(); // Forzar recarga en Safari
            }
        });

        card.addEventListener('mouseleave', () => {
            img.src = originalSrc + "?t=" + new Date().getTime();
        });
    });

    // Función para agregar efecto hover a los botones dentro de los modales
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
                }
            });

            button.addEventListener("mouseout", () => {
                img.setAttribute('src', originalSrc + "?t=" + new Date().getTime());
            });
        });
    }

    // Aplicar efecto de hover a los botones de los modales
    addHoverEffect("#administracion button");
    addHoverEffect("#comercial button");
    addHoverEffect("#sistemas button");

});