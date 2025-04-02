document.addEventListener("DOMContentLoaded", () => {
    const accesosUsuario = {
        Accs_Inv: gusuario.Accs_Inv === "ACCESO",
        Accs_Asis: gusuario.Accs_Asis === "ACCESO",
        Accs_Reser: gusuario.Accs_Reser === "ACCESO",
        Accs_Fis: gusuario.Accs_Fis === "ACCESO",
        Accs_BI: gusuario.Accs_BI === "ACCESO",
        Accs_Vaca: gusuario.Accs_Vaca === "ACCESO",
        Accs_Tickets: gusuario.Accs_Tickets === "ACCESO",
        Accs_RConsejo: gusuario.Accs_RConsejo === "ACCESO",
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



document.querySelector(".card.next7--card").addEventListener("click", function () {
    document.getElementById("modalWarning").classList.add("show");
});
document.getElementById("closeModal").addEventListener("click", function () {
    document.getElementById("modalWarning").classList.remove("show");
});
document.getElementById("closeButton").addEventListener("click", function () {
    document.getElementById("modalWarning").classList.remove("show");
});




document.addEventListener("DOMContentLoaded", function () {
    const cardProcesosPoliticas = document.querySelector(".next8--card");

    if (cardProcesosPoliticas) {
        cardProcesosPoliticas.addEventListener("click", function () {
            if (permisosUsuario.Accs_PP.trim() === "ACCESO") {
                fetch("/Acceso/GetReportLink", {
                    method: "POST",
                    headers: { "Content-Type": "application/json" },
                    body: JSON.stringify({ buttonId: "procesos_politicas" }) // ID específico para este caso
                })
                    .then(response => response.json())
                    .then(data => {
                        if (data.success) {
                            window.open(data.url, "_blank"); // Abre la URL en una nueva pestaña
                        } else {
                            alert(data.message || "No se pudo obtener el enlace.");
                        }
                    })
                    .catch(error => {
                        console.error("Error:", error);
                        alert("Ocurrió un error al comunicarse con el servidor.");
                    });
            } else {
                alert("No tienes acceso a Procesos y Políticas.");
            }
        });
    }
});
