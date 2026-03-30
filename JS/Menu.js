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
        Accs_AdmUser: gusuario.Accs_AdmUser === "ACCESO",
        Accs_DATA: gusuario.Accs_DATA === "ACCESO",
        Accs_Comi: gusuario.Accs_Comi === "ACCESO",
        Accs_Tools: gusuario.Accs_Tools === "ACCESO"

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


//document.addEventListener("DOMContentLoaded", () => {
//    var ticketcard = document.querySelector('.next5--card[data-acceso="Accs_Tickets"]');
//    ticketcard.addEventListener('click', function () {
//        window.location.href = "https://web.alden.mx:8102/login/auth";
//    });
    
//});

//document.addEventListener("DOMContentLoaded", () => {
//    var ticketcard = document.querySelector('.next5--card[data-acceso="Accs_Tickets"]');
//    var user = "@gusuario.Nombre";
//    var sucursal = "@gusuario.Sucursal";
//    var correo = "@gusuario.Correo";

//    ticketcard.addEventListener('click', function () {
//        window.location.href = '@Url.Action("Tickets", "DashboardTI")'
//            + '?nombre=' + encodeURIComponent(user)
//            + '&sucursal=' + encodeURIComponent(sucursal)
//            + '&correo=' + encodeURIComponent(correo);
//    });

//});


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






/* CARRETE */
document.addEventListener("DOMContentLoaded", function () {
    const modal = document.getElementById("modalCarrete");
    const container = document.getElementById("carreteContainer");
    const closeBtn = document.getElementById("closeCarrete");
    const nextBtn = document.getElementById("nextSlide");
    const prevBtn = document.getElementById("prevSlide");
    const indicatorsContainer = document.getElementById("carreteIndicators");

    let slides = [];
    let currentIndex = 0;
    let interval;


    function fetchImages() {
        fetch('/Acceso/GetCarreteImages')
            .then(response => {
                if (!response.ok) throw new Error("Error HTTP: " + response.status);
                return response.json();
            })
            .then(images => {
                console.log(images);

                // Ocultar modal inmediatamente si no hay imágenes
                if (!images || images.length === 0) {
                    modal.classList.add("hidden");
                    return; // Salir sin hacer nada más
                }

                container.innerHTML = "";
                images.forEach((imgSrc, index) => {
                    const slide = document.createElement("div");
                    slide.classList.add("carrete-slide");
                    if (index === 0) slide.classList.add("active");

                    const img = document.createElement("img");
                    img.src = imgSrc;
                    img.alt = "Imagen " + (index + 1);

                    slide.appendChild(img);
                    container.appendChild(slide);
                });

                slides = document.querySelectorAll(".carrete-slide");
                createIndicators();
                showSlide(currentIndex);
                startSlider();
            })
            .catch(error => {
                console.error("Error al cargar imágenes:", error);
                modal.classList.add("hidden"); // También ocultar en caso de error
            });
    }

    function createIndicators() {
        indicatorsContainer.innerHTML = "";
        slides.forEach((_, i) => {
            const dot = document.createElement("span");
            dot.addEventListener("click", () => {
                currentIndex = i;
                showSlide(currentIndex);
                restartSlider();
            });
            indicatorsContainer.appendChild(dot);
        });
    }

    function updateIndicators() {
        indicatorsContainer.querySelectorAll("span").forEach((dot, i) => {
            dot.classList.toggle("active", i === currentIndex);
        });
    }

    function showSlide(index) {
        slides.forEach((slide, i) => {
            slide.classList.toggle("active", i === index);
        });
        updateIndicators();
    }

    function nextSlide() {
        currentIndex = (currentIndex + 1) % slides.length;
        showSlide(currentIndex);
    }

    function prevSlideFunc() {
        currentIndex = (currentIndex - 1 + slides.length) % slides.length;
        showSlide(currentIndex);
    }

    function startSlider() {
        interval = setInterval(nextSlide, 8000);
    }

    function stopSlider() {
        clearInterval(interval);
    }

    function restartSlider() {
        stopSlider();
        startSlider();
    }

    nextBtn.addEventListener("click", () => {
        nextSlide();
        restartSlider();
    });

    prevBtn.addEventListener("click", () => {
        prevSlideFunc();
        restartSlider();
    });

    closeBtn.addEventListener("click", closeModal);

    modal.addEventListener("click", (e) => {
        if (e.target === modal) closeModal();
    });

    window.addEventListener("keydown", (e) => {
        if (modal.classList.contains("hidden")) return;
        if (e.key === "Escape") closeModal();
        if (e.key === "ArrowRight") {
            nextSlide();
            restartSlider();
        }
        if (e.key === "ArrowLeft") {
            prevSlideFunc();
            restartSlider();
        }
    });

    function closeModal() {
        modal.classList.add("hidden");
        stopSlider();
    }

    fetchImages();
});





