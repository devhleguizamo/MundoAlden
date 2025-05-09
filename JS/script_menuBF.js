document.addEventListener('DOMContentLoaded', function () {
    // Recorre todas las tarjetas con clase "card"
    document.querySelectorAll('.card').forEach(function (card) {
        card.addEventListener('click', function () {
            const buttonId = card.getAttribute('data-action');

            // Verifica que se haya definido el atributo data-action
            if (!buttonId || buttonId === '#') {
                alert('No se ha configurado el enlace para esta tarjeta.');
                return;
            }

            // Realiza la solicitud al backend para obtener la URL correspondiente
            fetch('/Acceso/GetReportLink', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify({ buttonId: buttonId })
            })
                .then(response => response.json())
                .then(data => {
                    if (data.success && data.url) {
                        // Abre el enlace en una nueva pestaña
                        window.open(data.url, '_blank');
                    } else {
                        alert(data.message || 'No se pudo obtener el enlace. Verifica la clave o consulta con el administrador.');
                    }
                })
                .catch(error => {
                    console.error('Error al obtener el enlace:', error);
                    alert('Ocurrió un error al intentar abrir el enlace.');
                });
        });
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
