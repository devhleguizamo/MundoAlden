document.addEventListener('DOMContentLoaded', () => {
    validarAccesosCards();
});

/* =========================
   VALIDAR ACCESOS DINÁMICOS
========================= */
async function validarAccesosCards() {
    const cards = document.querySelectorAll('.card[data-herramienta]');
    if (!cards.length) return;

    // Obtener el nombre del usuario de la variable global
    const usuarioNombre = nombreUsuario;

    for (const card of cards) {
        const herramienta = card.dataset.herramienta;
        await validarAcceso(card, herramienta, usuarioNombre);
    }
}

/* =========================
   CONSULTA AL BACKEND
========================= */
async function validarAcceso(card, herramienta, usuarioNombre = null) {
    try {
        // Construir la URL con parámetros
        let url = `/Acceso/TieneAccesoHerramienta?herramienta=${encodeURIComponent('Accs_'+herramienta)}`;

        // Agregar el nombre del usuario si está disponible
        if (usuarioNombre) {
            url += `&usuarioNombre=${encodeURIComponent(usuarioNombre)}`;
        }

        const response = await fetch(url, {
            method: 'GET',
            headers: {
                'Accept': 'application/json',
                'Content-Type': 'application/json'
            }
        });

        if (!response.ok) {
            card.remove();
            return;
        }

        const data = await response.json();

        if (!data.tieneAcceso) {
            card.remove();
            return;
        }

        mostrarCard(card);

    } catch (error) {
        console.error(`Error validando acceso a ${herramienta}`, error);
        card.remove();
    }
}

/* =========================
   MOSTRAR CARD (GSAP)
========================= */
function mostrarCard(card) {
    card.style.opacity = '0';
    card.style.transform = 'translateY(40px) scale(0.95)';

    gsap.to(card, {
        opacity: 1,
        y: 0,
        scale: 1,
        duration: 0.6,
        ease: 'back.out(1.7)'
    });
}