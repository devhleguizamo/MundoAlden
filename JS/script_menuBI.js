document.addEventListener('DOMContentLoaded', function () {
    // Configuración centralizada de modales
    const modalsConfig = {
        'card-admin': {
            modalId: 'administracion',
            accessVar: 'gusuarioAccs_ReAdm',
            closeClass: 'close3'
        },
        'card-comercial': {
            modalId: 'comercial',
            accessVar: 'gusuarioAccs_ReCom',
            closeClass: 'spanCo'
        },
        'NMA': {
            modalId: 'gestion-humana',
            accessVar: 'gusuarioAccs_ReGes',
            closeClass: 'spanGH'
        },
        'card-sistemas': {
            modalId: 'sistemas',
            accessVar: 'gusuarioAccs_ReTI',
            closeClass: 'spanTI'
        }
    };

    // Ocultar cards sin acceso y configurar las visibles
    document.querySelectorAll('.card').forEach(card => {
        const cardId = card.id;
        const config = modalsConfig[cardId];

        if (config) {
            // Verificar acceso al menú
            if (!hasMenuAccess(config.accessVar)) {
                // Ocultar completamente la card si no hay acceso
                card.style.display = 'none';
                return;
            }

            // Configurar eventos solo para cards con acceso
            card.addEventListener('click', function () {
                openModalAndLoadButtons(config.modalId, cardId);
            });

            // Configurar botón de cierre del modal correspondiente
            const closeBtn = document.querySelector(`#${config.modalId} .${config.closeClass}`);
            if (closeBtn) {
                closeBtn.addEventListener('click', function () {
                    closeModal(config.modalId);
                });
            }
        }
    });

    // Reorganizar las cards visibles después de ocultar algunas
    reorganizarCardsVisibles();

    // Cerrar modal al hacer clic fuera del contenido
    document.querySelectorAll('.modal').forEach(modal => {
        modal.addEventListener('click', function (e) {
            if (e.target === this) {
                closeModal(this.id);
            }
        });
    });

    // Configurar efectos hover para las tarjetas visibles
    setupCardHoverEffects();
});

// Función para reorganizar las cards visibles
function reorganizarCardsVisibles() {
    const container = document.querySelector('.caja');
    if (!container) return;

    // Obtener todas las cards visibles
    const visibleCards = Array.from(document.querySelectorAll('.card')).filter(card => {
        return card.style.display !== 'none';
    });

    // Limpiar el contenedor
    container.innerHTML = '';

    // Agregar solo las cards visibles
    visibleCards.forEach(card => {
        container.appendChild(card);
    });
}

// Función para verificar acceso (se mantiene igual)
function hasMenuAccess(accessVar) {
    return window[accessVar] && window[accessVar] === '78E73102';
}
// =============== FUNCIONES PRINCIPALES ===============

/**
 * Verifica si el usuario tiene acceso a un menú específico
 * @param {string} accessVar - Nombre de la variable global que contiene el permiso
 * @returns {boolean} - True si tiene acceso, False si no
 */
function hasMenuAccess(accessVar) {
    // Verificar si la variable global existe y tiene el valor de acceso
    return window[accessVar] && window[accessVar] === '78E73102';
}

/**
 * Abre el modal y carga los botones correspondientes
 * @param {string} modalId - ID del modal a abrir
 * @param {string} cardId - ID de la tarjeta que activó el modal
 */
function openModalAndLoadButtons(modalId, cardId) {
    // Mostrar el modal inmediatamente
    showModal(modalId);

    // Mostrar estado de carga
    showLoadingState(modalId, true);

    // Mapear cardId a tipo de menú (puedes ajustar esto según tus necesidades)
    const menuTypeMap = {
        'card-admin': 'admin',
        'card-comercial': 'comercial',
        'NMA': 'gestion',
        'card-sistemas': 'sistemas'
    };

    const menuType = menuTypeMap[cardId] || cardId.replace('card-', '');

    // Cargar los botones dinámicamente
    loadMenuButtons(modalId, menuType);
}

/**
 * Carga los botones del menú desde el servidor
 * @param {string} modalId - ID del modal
 * @param {string} menuType - Tipo de menú a cargar
 */
async function loadMenuButtons(modalId, menuType) {
    try {
        const response = await fetch('/Acceso/GetMenuButtons', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({
                menu: menuType,
                email: guserEmail // Variable global con el correo del usuario
            })
        });

        const data = await response.json();

        if (data.success) {
            if (data.buttons && data.buttons.length > 0) {
                renderButtons(modalId, data.buttons);
            } else {
                showEmptyState(modalId, 'No tienes acceso a ningún reporte en esta sección');
            }
        } else {
            showErrorState(modalId, data.message || 'Error al cargar los botones');
        }
    } catch (error) {
        console.error('Error al cargar botones:', error);
        showErrorState(modalId, 'Error de conexión con el servidor');
    } finally {
        showLoadingState(modalId, false);
    }
}

/**
 * Renderiza los botones en el modal
 * @param {string} modalId - ID del modal
 * @param {Array} buttons - Lista de botones a renderizar
 */
function renderButtons(modalId, buttons) {
    const buttonsContainer = document.querySelector(`#${modalId} .modal-buttons-container`);
    buttonsContainer.innerHTML = '';

    if (!buttons || buttons.length === 0) {
        buttonsContainer.innerHTML = '<div class="no-buttons">No tienes acceso a ningún reporte en esta sección</div>';
        return;
    }

    // Agrupar botones por sección
    const sections = {};
    buttons.forEach(button => {
        if (!sections[button.Seccion]) {
            sections[button.Seccion] = [];
        }
        sections[button.Seccion].push(button);
    });

    // Crear secciones en fila
    for (const [sectionName, sectionButtons] of Object.entries(sections)) {
        const sectionDiv = document.createElement('div');
        sectionDiv.className = 'button-group';

        const h2 = document.createElement('h2');
        h2.textContent = sectionName;
        sectionDiv.appendChild(h2);

        // Agregar botones en columna
        sectionButtons.forEach(button => {
            const btn = document.createElement('button');
            btn.id = button.ButtonId;

            // Generar nombres de imágenes
            const normalImage = `/IMAGENES/${button.ButtonId}-negro.png`;
            const hoverImage = `/IMAGENES/${button.ButtonId}-white.png`;

            btn.innerHTML = `
                <img src="${normalImage}" data-hover="${hoverImage}" 
                     alt="${button.Nombre}" width="30" height="30">
                <span>${button.Nombre}</span>
            `;

            // Precargar imagen hover
            preloadImage(hoverImage);

            btn.addEventListener('click', () => openReport(button.ButtonId, button.Link));
            sectionDiv.appendChild(btn);
        });

        buttonsContainer.appendChild(sectionDiv);
    }

    // Configurar efectos hover
    setupButtonHoverEffects(modalId);
}

// =============== FUNCIONES AUXILIARES ===============

function showModal(modalId) {
    const modal = document.getElementById(modalId);
    if (modal) {
        modal.classList.add('show');
        document.body.style.overflow = 'hidden'; // Deshabilitar scroll
    }
}

function closeModal(modalId) {
    const modal = document.getElementById(modalId);
    if (modal) {
        modal.classList.remove('show');
        document.body.style.overflow = ''; // Restaurar scroll
    }
}

function showLoadingState(modalId, show) {
    const container = document.querySelector(`#${modalId} .modal-buttons-container`);
    if (!container) return;

    if (show) {
        container.innerHTML = '<div class="loading-spinner"></div>';
    }
}

function showEmptyState(modalId, message) {
    const container = document.querySelector(`#${modalId} .modal-buttons-container`);
    if (container) {
        container.innerHTML = `<div class="empty-message">${message}</div>`;
    }
}

function showErrorState(modalId, message) {
    const container = document.querySelector(`#${modalId} .modal-buttons-container`);
    if (container) {
        container.innerHTML = `<div class="error-message">${message}</div>`;
    }
}

function showAccessDeniedMessage() {
    alert('No tienes acceso a esta sección.');
}

function groupButtonsBySection(buttons) {
    const sections = {};
    buttons.forEach(button => {
        if (!sections[button.Seccion]) {
            sections[button.Seccion] = [];
        }
        sections[button.Seccion].push(button);
    });
    return sections;
}

function createButtonGroup(sectionName, buttons) {
    const groupDiv = document.createElement('div');
    groupDiv.className = 'button-group';

    const h2 = document.createElement('h2');
    h2.textContent = sectionName;
    groupDiv.appendChild(h2);

    buttons.forEach(button => {
        const btn = document.createElement('button');
        btn.id = button.ButtonId;
        btn.title = button.Nombre;

        // Generar nombres de imágenes basados en ButtonId
        const normalImage = `/IMAGENES/${button.ButtonId}-negro.png`;
        const hoverImage = `/IMAGENES/${button.ButtonId}-white.png`;

        btn.innerHTML = `
            <img src="${normalImage}" data-hover="${hoverImage}" 
                 alt="${button.Nombre}" width="30" height="30">
            <span>${button.Nombre}</span>
        `;

        // Precargar imagen hover
        preloadImage(hoverImage);

        btn.addEventListener('click', () => openReport(button.ButtonId, button.Link));
        groupDiv.appendChild(btn);
    });

    return groupDiv;
}

function openReport(buttonId, link) {
    const newWindow = window.open('', '_blank');
    newWindow.document.write(`
        <html>
            <head>
                <title>Reporte - ${buttonId}</title>
                <link rel="icon" type="image/png" href="https://web.alden.mx/Imagenes/AldenIcono.png">
                <style>
                    body { margin: 0; overflow: hidden; }
                    iframe { width: 100%; height: 100vh; border: none; }
                </style>
            </head>
            <body>
                <iframe src="${link}"></iframe>
            </body>
        </html>
    `);
}

function setupCardHoverEffects() {
    document.querySelectorAll('.card').forEach(card => {
        const img = card.querySelector('img');
        if (!img) return;

        const originalSrc = img.src;
        const hoverSrc = img.dataset.hover;

        // Precargar imagen hover
        if (hoverSrc) preloadImage(hoverSrc);

        card.addEventListener('mouseenter', () => {
            if (hoverSrc) img.src = hoverSrc;
        });

        card.addEventListener('mouseleave', () => {
            img.src = originalSrc;
        });
    });
}

function setupButtonHoverEffects(modalId) {
    document.querySelectorAll(`#${modalId} button`).forEach(button => {
        const img = button.querySelector('img');
        if (!img) return;

        const originalSrc = img.src;
        const hoverSrc = img.dataset.hover;

        button.addEventListener('mouseenter', () => {
            if (hoverSrc) img.src = hoverSrc;
        });

        button.addEventListener('mouseleave', () => {
            img.src = originalSrc;
        });
    });
}

function preloadImage(url) {
    const img = new Image();
    img.src = url;
}

// =============== ESTILOS DINÁMICOS ===============

const dynamicStyles = `
    .loading-spinner {
        border: 4px solid rgba(0, 0, 0, 0.1);
        border-radius: 50%;
        border-top: 4px solid #3498db;
        width: 40px;
        height: 40px;
        animation: spin 1s linear infinite;
        margin: 20px auto;
    }
    
    @keyframes spin {
        0% { transform: rotate(0deg); }
        100% { transform: rotate(360deg); }
    }
    
    .empty-message, .error-message {
        text-align: center;
        padding: 20px;
        color: #555;
    }
    
    .error-message {
        color: #e74c3c;
    }
    
    .modal-buttons-container {
        min-height: 200px;
        display: flex;
        flex-direction: row;
        gap: 20px;
    }
    
    .button-group h2 {
        margin-bottom: 10px;
        color: #fff;
        font-size: 1.2em;
    }
    
    .button-group button {
        display: flex;
        align-items: center;
        gap: 10px;
        padding: 10px 15px;
        margin: 5px 0;
        background: #f8f8f8;
        border: 1px solid #ddd;
        border-radius: 4px;
        cursor: pointer;
        transition: all 0.3s ease;
        text-align: left;
        width: 100%;
    }
    
    .button-group button:hover {
        background: #023E5C;
        transform: translateY(-2px);
        box-shadow: 0 2px 5px rgba(0,0,0,0.1);
    }
`;

// Añadir estilos al documento
const styleElement = document.createElement('style');
styleElement.innerHTML = dynamicStyles;
document.head.appendChild(styleElement);