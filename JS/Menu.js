document.addEventListener("DOMContentLoaded", () => {
    const accesosUsuario = {
        Accs_Inv: gusuario.Accs_Inv === "ACCESO",
        Accs_Asis: gusuario.Accs_Asis === "ACCESO",
        Accs_Reser: gusuario.Accs_Reser === "ACCESO",
        Accs_Fis: gusuario.Accs_Fis === "ACCESO",
        Accs_BI: gusuario.Accs_BI === "ACCESO", // Agrega más accesos si es necesario
        Accs_Vaca: gusuario.Accs_Vaca === "ACCESO",
        Accs_Tickets: gusuario.Accs_Tickets === "ACCESO",
    };

    // Recorre todas las tarjetas
    document.querySelectorAll(".card").forEach((card) => {
        const acceso = card.getAttribute("data-acceso");

        // Si el usuario no tiene acceso, deshabilita la tarjeta
        if (!accesosUsuario[acceso]) {
            card.classList.add("disabled");
        }
    });
});


document.addEventListener("DOMContentLoaded", () => {
    var ticketcard = document.querySelector('.next5--card[data-acceso="Accs_Tickets"]');
    ticketcard.addEventListener('click', function () {
        window.location.href = "https://web.alden.mx:8102/login/auth";
    });
    
});
