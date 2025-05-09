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
        Accs_DGK: gusuario.Accs_DGK === "ACCESO",
        Accs_PLP: gusuario.Accs_PLP === "ACCESO",
        Accs_CDF: gusuario.Accs_CDF === "ACCESO",
        Accs_AdmUser: gusuario.Accs_AdmUser === "ACCESO"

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



//document.querySelector(".card.next--card").addEventListener("click", function () {
//    document.getElementById("modalWarning").classList.add("show");
//});

document.getElementById("closeModal").addEventListener("click", function () {
    document.getElementById("modalWarning").classList.remove("show");
});
document.getElementById("closeButton").addEventListener("click", function () {
    document.getElementById("modalWarning").classList.remove("show");
});






// FUNCION PARA LA ==> CONSULTA DE DATOS FISCALES
document.addEventListener("DOMContentLoaded", function () {
    const datosfiscales = document.querySelector(".next14--card");

    if (datosfiscales) {
        datosfiscales.addEventListener("click", function () {
            if (permisosUsuario.Accs_CDF.trim() === "ACCESO") {
                fetch("/Acceso/GetReportLink", {
                    method: "POST",
                    headers: { "Content-Type": "application/json" },
                    body: JSON.stringify({ buttonId: "consultadf" }) // ID específico para este caso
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
                alert("No tienes acceso a Boveda Proveedores.");
            }
        });
    }
});






// FUNCION PARA LA ==> DEALER GEEK
document.addEventListener("DOMContentLoaded", function () {
    const DealerGeek = document.querySelector(".next11--card");

    if (DealerGeek) {
        DealerGeek.addEventListener("click", function () {
            if (permisosUsuario.Accs_DGK.trim() === "ACCESO") {
                fetch("/Acceso/GetReportLink", {
                    method: "POST",
                    headers: { "Content-Type": "application/json" },
                    body: JSON.stringify({ buttonId: "DGK" }) // ID específico para este caso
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
                alert("No tienes acceso a Boveda Proveedores.");
            }
        });
    }
});




/* CARRETE */
document.addEventListener("DOMContentLoaded", function () {
    const slides = document.querySelectorAll(".carrete-slide");
    const modal = document.getElementById("modalCarrete");
    const closeBtn = document.getElementById("closeCarrete");
    let currentIndex = 0;

    function showSlide(index) {
        slides.forEach((slide, i) => {
            slide.classList.toggle("active", i === index);
        });
    }

    function nextSlide() {
        currentIndex = (currentIndex + 1) % slides.length;
        showSlide(currentIndex);
    }

    showSlide(currentIndex);
    const interval = setInterval(nextSlide, 5000); // cada 3s

    // Cerrar con botón X
    closeBtn.addEventListener("click", () => {
        modal.style.display = "none";
        clearInterval(interval);
    });

    // Cerrar haciendo clic fuera del contenido
    window.addEventListener("click", (e) => {
        if (e.target === modal) {
            modal.style.display = "none";
            clearInterval(interval);
        }
    });
});
