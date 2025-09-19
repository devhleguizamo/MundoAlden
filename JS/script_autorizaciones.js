document.addEventListener("DOMContentLoaded", () => {
    const table = document.getElementById("dataTable");
    const tableHeaders = document.getElementById("tableHeaders");
    const tableBody = document.getElementById("tableBody");
    const loading = document.getElementById("loading");
    const selectedCount = document.getElementById("selectedCount");
    const btnAuthorize = document.getElementById("btnAuthorize");
    let selectedRecords = new Set();

    // 🚀 Función para formatear fechas desde formato JSON .NET (solo fecha)
    function formatDate(dateString) {
        if (!dateString || typeof dateString !== 'string') {
            return dateString;
        }

        // Verificar si es una fecha en formato /Date(timestamp)/
        const match = dateString.match(/\/Date\((\d+)\)\//);
        if (match) {
            const timestamp = parseInt(match[1]);
            const date = new Date(timestamp);

            // Formatear fecha solo como DD/MM/YYYY (sin hora)
            const day = date.getDate().toString().padStart(2, '0');
            const month = (date.getMonth() + 1).toString().padStart(2, '0');
            const year = date.getFullYear();

            return `${day}/${month}/${year}`;
        }

        return dateString;
    }

    // 🚀 Función para detectar si un valor es una fecha
    function isDateField(fieldName, value) {
        // Lista de nombres de campos que típicamente contienen fechas
        const dateFields = ['fecha', 'date', 'created', 'updated', 'timestamp', 'time'];

        // Verificar por nombre del campo
        const fieldLower = fieldName.toLowerCase();
        const isDateByName = dateFields.some(dateField => fieldLower.includes(dateField));

        // Verificar por formato del valor
        const isDateByFormat = typeof value === 'string' && value.match(/\/Date\(\d+\)\//);

        return isDateByName || isDateByFormat;
    }

    // 🚀 Cargar registros desde el backend
    fetch("/Autorizaciones/ObtenerRegistros")
        .then(res => res.json())
        .then(data => {
            loading.style.display = "none";
            table.style.display = "table";

            if (data.length === 0) {
                tableBody.innerHTML = "<tr><td colspan='100%' style='text-align: center; padding: 2rem; color: var(--medium-gray);'>📋 No hay registros disponibles</td></tr>";
                return;
            }

            // Crear encabezados dinámicos
            const headers = Object.keys(data[0]);
            headers.push("Seleccionar");

            // Crear encabezados con mejores nombres
            tableHeaders.innerHTML = headers.map(h => {
                let displayName = h;
                if (h === "Seleccionar") {
                    displayName = "Seleccionar";
                } else {
                    // Capitalizar primera letra y reemplazar guiones bajos
                    displayName = h.replace(/_/g, ' ')
                        .replace(/([A-Z])/g, ' $1')
                        .replace(/^./, str => str.toUpperCase())
                        .trim();
                }
                return `<th>${displayName}</th>`;
            }).join("");

            // Limpiar tbody antes de agregar filas
            tableBody.innerHTML = "";

            // 🚀 DEBUG: Verificar estructura de datos
            console.log("Primer registro de datos:", data[0]);
            console.log("Claves disponibles:", Object.keys(data[0]));

            // Crear filas
            data.forEach((row, index) => {
                const tr = document.createElement("tr");

                // 🚀 Encontrar el campo ID correcto
                let recordId = row.Id || row.id || row.ID || row.RecordId || row.record_id;

                // Si no existe ningún ID, usar el índice como fallback
                if (recordId === undefined || recordId === null) {
                    // Intentar con la primera columna que parezca un ID
                    const possibleIdFields = Object.keys(row).filter(key =>
                        key.toLowerCase().includes('id') ||
                        key.toLowerCase() === 'key' ||
                        key.toLowerCase() === 'codigo'
                    );

                    if (possibleIdFields.length > 0) {
                        recordId = row[possibleIdFields[0]];
                        console.log(`Usando ${possibleIdFields[0]} como ID:`, recordId);
                    } else {
                        recordId = index; // Usar índice como último recurso
                        console.warn(`No se encontró campo ID, usando índice: ${recordId}`);
                    }
                }

                console.log(`Fila ${index}: ID = ${recordId}`); // Debug cada fila

                headers.forEach(header => {
                    const td = document.createElement("td");

                    if (header === "Seleccionar") {
                        td.innerHTML = `
                            <label class="switch">
                                <input type="checkbox" class="record-checkbox" data-id="${recordId}">
                                <span class="slider"></span>
                            </label>
                        `;
                    } else {
                        let cellValue = row[header];

                        // Formatear fechas si es necesario
                        if (isDateField(header, cellValue)) {
                            cellValue = formatDate(cellValue);
                        }

                        // Manejar valores nulos o undefined
                        if (cellValue === null || cellValue === undefined) {
                            cellValue = "-";
                            td.style.color = "var(--medium-gray)";
                            td.style.fontStyle = "italic";
                        }

                        td.textContent = cellValue;

                        // Agregar tooltip para textos largos
                        if (typeof cellValue === 'string' && cellValue.length > 30) {
                            td.title = cellValue;
                            td.style.cursor = "help";
                        }
                    }

                    tr.appendChild(td);
                });

                tableBody.appendChild(tr);
            });

            // ✅ DELEGACIÓN DE EVENTOS CORRECTA PARA CHECKBOXES
            tableBody.addEventListener("change", function (e) {
                // Verificar que el elemento que cambió es un checkbox de registro
                if (e.target && e.target.classList.contains("record-checkbox")) {
                    const checkbox = e.target;
                    const id = checkbox.getAttribute("data-id"); // Usar getAttribute en lugar de dataset
                    const row = checkbox.closest('tr');

                    console.log("Checkbox changed, ID:", id); // Debug

                    if (checkbox.checked) {
                        selectedRecords.add(id);
                        row.style.backgroundColor = "rgba(39, 174, 96, 0.1)";
                        row.style.transform = "scale(1.01)";
                    } else {
                        selectedRecords.delete(id);
                        row.style.backgroundColor = "";
                        row.style.transform = "";
                    }

                    // Actualizar contador y botón
                    selectedCount.textContent = selectedRecords.size;
                    btnAuthorize.disabled = selectedRecords.size === 0;

                    console.log("Selected records:", [...selectedRecords]); // Debug

                    // Animar contador cuando cambia
                    selectedCount.style.transform = "scale(1.2)";
                    setTimeout(() => {
                        selectedCount.style.transform = "scale(1)";
                    }, 200);
                }
            });
        })
        .catch(err => {
            console.error("Error cargando datos:", err);
            loading.style.display = "none";
            tableBody.innerHTML = "<tr><td colspan='100%' style='text-align: center; padding: 2rem; color: var(--danger-color);'>❌ Error al cargar los datos</td></tr>";
        });

    // 🚀 Abrir modal al hacer clic en autorizar
    btnAuthorize.addEventListener("click", function () {
        if (selectedRecords.size === 0) return;

        // Actualizar mensaje de confirmación
        const confirmMessage = document.getElementById("confirmMessage");
        confirmMessage.textContent = `¿Está seguro de que desea autorizar ${selectedRecords.size} registro(s)?`;

        // Mostrar lista de IDs seleccionados
        const list = document.getElementById("selectedIdsList");
        list.innerHTML = "";

        [...selectedRecords].forEach(id => {
            const li = document.createElement("li");
            li.className = "list-group-item d-flex justify-content-between align-items-center";
            li.innerHTML = `
                <span>ID: ${id}</span>
                <span class="badge badge-primary badge-pill">✓</span>
            `;
            list.appendChild(li);
        });

        // Mostrar modal usando jQuery (compatible con Bootstrap 4)
        $('#confirmModal').modal({
            backdrop: 'static',
            keyboard: false
        });
    });

    // 🚀 Confirmar autorización desde el modal
    document.getElementById("btnConfirm").addEventListener("click", function () {
        // Cerrar modal primero
        $('#confirmModal').modal('hide');

        // Deshabilitar botón durante el proceso
        btnAuthorize.disabled = true;
        const originalText = btnAuthorize.textContent;
        btnAuthorize.textContent = "Autorizando...";

        // Convertir Set a Array para envío
        const idsToAuthorize = [...selectedRecords];

        console.log("Enviando IDs:", idsToAuthorize); // Debug

        fetch("/Autorizaciones/AutorizarRegistros", {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
                "X-Requested-With": "XMLHttpRequest"
            },
            body: JSON.stringify(idsToAuthorize)
        })
            .then(response => {
                if (!response.ok) {
                    throw new Error(`HTTP error! status: ${response.status}`);
                }
                return response.json();
            })
            .then(resp => {
                if (resp.success) {
                    // Mostrar mensaje de éxito
                    const successAlert = document.getElementById("successAlert");
                    successAlert.textContent = `✅ ${selectedRecords.size} registro(s) autorizado(s) correctamente.`;
                    successAlert.style.display = "block";

                    // Scroll hacia arriba para mostrar la alerta
                    window.scrollTo({ top: 0, behavior: 'smooth' });

                    // Ocultar alerta después de 3 segundos y recargar
                    setTimeout(() => {
                        location.reload();
                    }, 2500);
                } else {
                    throw new Error(resp.message || "Error desconocido");
                }
            })
            .catch(err => {
                console.error("Error en autorización:", err);

                // Mostrar mensaje de error
                const errorAlert = document.getElementById("errorAlert");
                errorAlert.textContent = "❌ Error al autorizar: " + err.message;
                errorAlert.style.display = "block";

                // Restaurar botón
                btnAuthorize.disabled = selectedRecords.size === 0;
                btnAuthorize.textContent = originalText;

                // Scroll hacia arriba para mostrar la alerta
                window.scrollTo({ top: 0, behavior: 'smooth' });

                // Ocultar alerta después de 5 segundos
                setTimeout(() => {
                    errorAlert.style.display = "none";
                }, 5000);
            });
    });

    // 🚀 Manejar cancelación del modal
    document.getElementById("btnCancel").addEventListener("click", function () {
        $('#confirmModal').modal('hide');
    });

    // 🚀 Manejo completo del modal sin errores de accesibilidad
    let modalElement = $('#confirmModal');

    // Antes de mostrar el modal
    modalElement.on('show.bs.modal', function () {
        // Limpiar cualquier focus anterior
        document.activeElement.blur();
    });

    // Cuando el modal se muestra
    modalElement.on('shown.bs.modal', function () {
        // Enfocar el botón de confirmar después de un breve delay
        setTimeout(() => {
            const confirmButton = document.getElementById("btnConfirm");
            if (confirmButton) {
                confirmButton.focus();
            }
        }, 100);
    });

    // Antes de ocultar el modal
    modalElement.on('hide.bs.modal', function () {
        // Desenfocar cualquier elemento dentro del modal
        $(this).find(':focus').blur();
        $('.close').blur();
    });

    // Cuando el modal se oculta completamente
    modalElement.on('hidden.bs.modal', function () {
        // Limpiar completamente el estado del modal
        $(this).removeAttr('aria-hidden');
        $('body').removeClass('modal-open');
        $('.modal-backdrop').remove();

        // Devolver focus al botón de autorizar
        setTimeout(() => {
            if (btnAuthorize && btnAuthorize.focus) {
                btnAuthorize.focus();
            }
        }, 50);
    });

    // 🚀 Manejar el botón X de cerrar sin conflictos
    modalElement.on('click', '.close', function (e) {
        e.preventDefault();
        e.stopPropagation();

        // Desenfocar el botón antes de cerrar
        $(this).blur();

        // Cerrar modal después de un micro-delay
        setTimeout(() => {
            modalElement.modal('hide');
        }, 50);
    });

    // 🚀 Manejar ESC key
    $(document).on('keydown', function (e) {
        if (e.key === 'Escape' && modalElement.hasClass('show')) {
            e.preventDefault();
            modalElement.find(':focus').blur();
            modalElement.modal('hide');
        }
    });
});