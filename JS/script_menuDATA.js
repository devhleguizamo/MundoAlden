

// ENTRADA A VISTA REPORTE FISCAL
document.addEventListener('DOMContentLoaded', function () {
    var cardfis = document.getElementById('card-fis');

    cardfis.addEventListener('click', function () {
        if (gusuarioAccs_Fis.trim() === 'ACCESO') { // Verifica el acceso
            window.location.href = '/Acceso/AldenFiscal'; // Redirección a la acción ListasNegras en el controlador Acceso
        } else {
            alert('No tienes acceso a REPORTE FISCAL.');
        }
    });
});


// ENTRADA A VISTA REPORTE CONSEJO
document.addEventListener('DOMContentLoaded', function () {
    var cardrconsj = document.getElementById('card-rconsj');

    cardrconsj.addEventListener('click', function () {
        if (gusuarioAccs_RConsj.trim() === 'ACCESO') { // Verifica el acceso
            window.location.href = '/Acceso/AldenReConsejo'; // Redirección a la acción ListasNegras en el controlador Acceso
        } else {
            alert('No tienes acceso a REPORTE DE CONSEJO.');
        }
    });
});



// ENTRADA A VISTA REPORTE FISCAL
document.addEventListener('DOMContentLoaded', function () {
    var cardpp = document.getElementById('card-pp');

    cardpp.addEventListener('click', function () {
        if (gusuarioAccs_Accs_PP.trim() === 'ACCESO') { // Verifica el acceso
            window.location.href = '/Acceso/PLAN_PISO'; // Redirección a la acción ListasNegras en el controlador Acceso
        } else {
            alert('No tienes acceso a REPORTE PLAN PISO.');
        }
    });
});



// ENTRADA A VISTA REPORTE FISCAL
document.addEventListener('DOMContentLoaded', function () {
    var cardcc = document.getElementById('card-cc');

    cardcc.addEventListener('click', function () {
        if (gusuarioAccs_Accs_CC.trim() === 'ACCESO') { // Verifica el acceso
            window.location.href = '/Acceso/CARTERAS'; // Redirección a la acción ListasNegras en el controlador Acceso
        } else {
            alert('No tienes acceso a REPORTE CARTERAS.');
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
