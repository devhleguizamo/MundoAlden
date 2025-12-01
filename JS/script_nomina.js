// ============================================
// INICIALIZACIÓN AL CARGAR LA PÁGINA
// ============================================
document.addEventListener('DOMContentLoaded', function () {
    console.log('Variables globales en window:', {
        usuario: window.globalUser,
        sucursal: window.globalSucursal,
        correo: window.globalCorreo,
        marca: window.globalmarca
    });

    // Cargar filtros y vista dinámica
    cargarFiltros();
    // NO establecer mes actual - dejar en "Todos"
    configurarFormularioFiltros();
    cargarVistaDinamica(); // Carga inicial con registros autorizados
});

// ============================================
// CONFIGURACIÓN INICIAL
// ============================================

// Configurar el formulario de filtros
function configurarFormularioFiltros() {
    const formulario = document.querySelector('.content-filtro');

    if (formulario) {
        formulario.addEventListener('submit', function (e) {
            e.preventDefault();
            aplicarFiltros();
        });
        console.log('Formulario de filtros configurado');
    }

    // Agregar evento Enter al campo VIN
    const inputVin = document.querySelector('.vin');
    if (inputVin) {
        inputVin.addEventListener('keypress', function (e) {
            if (e.key === 'Enter') {
                e.preventDefault();
                aplicarFiltros();
            }
        });
    }
}

// ============================================
// FUNCIONES DE FILTRADO
// ============================================

// Función para aplicar los filtros
function aplicarFiltros() {
    mostrarCargando();

    // Obtener valores de los filtros
    const concepto = document.querySelector('.concepto').value;
    const ejercicio = document.querySelector('.ejercicio').value;
    const periodo = document.querySelector('.periodo').value;
    const vin = document.querySelector('.vin').value.trim();

    // Validar que al menos haya marca y sucursal
    if (!window.globalmarca || !window.globalSucursal) {
        mostrarError('Error: No se encontraron datos de marca o sucursal');
        ocultarCargando();
        return;
    }

    // Preparar los datos a enviar
    const datos = {
        marca: window.globalmarca,
        sucursal: window.globalSucursal,
        concepto: concepto,
        ejercicio: ejercicio,
        periodo: periodo,
        vin: vin,
        cargaInicial: false // Indicar que es un filtro manual
    };

    console.log('Aplicando filtros:', datos);

    fetch('/Comisiones/ObtenerVistaDinamicaNomina', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'X-Requested-With': 'XMLHttpRequest'
        },
        body: JSON.stringify(datos)
    })
        .then(response => {
            if (!response.ok) {
                throw new Error(`Error HTTP: ${response.status}`);
            }
            return response.json();
        })
        .then(data => {
            if (!data.success) {
                throw new Error(data.message || 'Error en los datos recibidos');
            }

            llenarTabla(data.encabezados, data.registros);

            // Mostrar información de resultados
            const totalRegistros = data.totalRegistros || 0;
            console.log(`Registros encontrados: ${totalRegistros}`);

            if (totalRegistros === 0) {
                mostrarMensajeInfo('No se encontraron registros autorizados con los filtros aplicados');
            } else {
                mostrarMensajeInfo(`Se encontraron ${totalRegistros} registro(s) autorizado(s)`);
            }
        })
        .catch(error => {
            mostrarError(error.message);
            console.error('Error al aplicar filtros:', error);
        })
        .finally(() => {
            ocultarCargando();
        });
}

// 🔥 FUNCIÓN PARA LIMPIAR FILTROS
function limpiarFiltros() {
    console.log('🧹 Limpiando filtros...');

    // Resetear todos los filtros a sus valores por defecto
    document.querySelector('.concepto').value = '';
    document.querySelector('.ejercicio').value = '2025';
    document.querySelector('.periodo').value = ''; // "Todos"
    document.querySelector('.vin').value = '';

    console.log('✓ Filtros limpiados');

    // Recargar vista con filtros limpios
    cargarVistaDinamica();
}

// ============================================
// CARGA INICIAL DE DATOS
// ============================================

// Función principal para cargar y mostrar la vista (carga inicial)
// 🔥 CARGA SOLO REGISTROS CON CONCEPTO Y AUTORIZADOS
function cargarVistaDinamica() {
    mostrarCargando();

    // Preparar los datos a enviar con valores iniciales
    // NO enviamos filtros específicos, solo marca y sucursal
    // El backend ya filtra por concepto no vacío y autorizadas
    const datos = {
        marca: window.globalmarca,
        sucursal: window.globalSucursal,
        concepto: '', // Vacío = todos los conceptos (pero que no sean NULL)
        ejercicio: '', // Vacío = todos los años
        periodo: '', // Vacío = todos los periodos
        vin: '', // Vacío = todos los VINs
        cargaInicial: true // Indicar que es carga inicial
    };

    console.log('🔥 Cargando vista inicial (solo registros con concepto y autorizados):', datos);

    fetch('/Comisiones/ObtenerVistaDinamicaNomina', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'X-Requested-With': 'XMLHttpRequest'
        },
        body: JSON.stringify(datos)
    })
        .then(response => {
            if (!response.ok) {
                throw new Error(`Error HTTP: ${response.status}`);
            }
            return response.json();
        })
        .then(data => {
            if (!data.success) {
                throw new Error(data.message || 'Error en los datos recibidos');
            }

            llenarTabla(data.encabezados, data.registros);
            console.log(`✓ Vista cargada: ${data.totalRegistros} registro(s) autorizado(s)`);

            // Mostrar mensaje informativo
            if (data.totalRegistros > 0) {
                mostrarMensajeInfo(`Mostrando ${data.totalRegistros} registro(s) autorizado(s) con concepto`);
            } else {
                mostrarMensajeInfo('No hay registros autorizados con concepto en este momento');
            }
        })
        .catch(error => {
            mostrarError(error.message);
            console.error('Error al cargar vista:', error);
        })
        .finally(() => {
            ocultarCargando();
        });
}

// ============================================
// CARGA DE FILTROS DINÁMICOS
// ============================================

// Función para cargar los filtros (conceptos de comisión)
function cargarFiltros() {
    const marca = encodeURIComponent(window.globalmarca);
    const sucursal = encodeURIComponent(window.globalSucursal);

    console.log('Cargando filtros para:', { marca, sucursal });

    fetch(`/Comisiones/ObtenerFiltrosNominas?marca=${marca}&sucursal=${sucursal}`, {
        method: 'GET',
        headers: {
            'X-Requested-With': 'XMLHttpRequest'
        }
    })
        .then(response => {
            if (!response.ok) {
                throw new Error(`Error HTTP al cargar filtros: ${response.status}`);
            }
            return response.json();
        })
        .then(data => {
            if (data.error) {
                console.error('Error del servidor:', data.error);
                mostrarErrorEnSelect();
                return;
            }

            llenarSelectConcepto(data.conceptosComision);
        })
        .catch(error => {
            console.error('Error al cargar filtros:', error);
            mostrarErrorEnSelect();
        });
}

// Función para llenar el select de CONCEPTO
function llenarSelectConcepto(conceptos) {
    const selectConcepto = document.querySelector('.concepto');

    if (!selectConcepto) {
        console.error('No se encontró el select de concepto');
        return;
    }

    // Limpiar opciones existentes
    selectConcepto.innerHTML = '';

    // Agregar opción por defecto
    const optionDefault = document.createElement('option');
    optionDefault.value = '';
    optionDefault.textContent = 'Todos los conceptos';
    selectConcepto.appendChild(optionDefault);

    // Agregar opciones de conceptos
    if (conceptos && conceptos.length > 0) {
        conceptos.forEach(concepto => {
            const option = document.createElement('option');
            option.value = concepto;
            option.textContent = concepto;
            selectConcepto.appendChild(option);
        });
        console.log(`✓ Se cargaron ${conceptos.length} concepto(s)`);
    } else {
        console.warn('⚠ No se recibieron conceptos de comisión');
        const optionVacio = document.createElement('option');
        optionVacio.value = '';
        optionVacio.textContent = 'No hay conceptos disponibles';
        selectConcepto.appendChild(optionVacio);
    }
}

// Mostrar error en el select de concepto
function mostrarErrorEnSelect() {
    const selectConcepto = document.querySelector('.concepto');
    if (selectConcepto) {
        selectConcepto.innerHTML = '<option value="">Error al cargar conceptos</option>';
    }
}

// ============================================
// RENDERIZADO DE TABLA
// ============================================

// Función para llenar la tabla con los datos
function llenarTabla(encabezados, registros) {
    const tabla = document.getElementById('tablaComisiones');

    if (!tabla) {
        console.error('No se encontró la tabla con id "tablaComisiones"');
        return;
    }

    tabla.innerHTML = '';

    // Buscar los índices de las columnas importantes
    const indiceVIN = encabezados.findIndex(enc => enc.toUpperCase() === 'VIN');
    const indiceEstatus = encabezados.findIndex(enc => enc.toUpperCase() === 'ESTATUS');

    if (indiceVIN === -1) {
        console.error('No se encontró la columna VIN en los encabezados.');
        mostrarError('Error: No se encontró la columna VIN en los datos');
        return;
    }

    // Crear colgroup dinámico
    const colgroup = document.createElement('colgroup');
    encabezados.forEach(() => {
        const col = document.createElement('col');
        colgroup.appendChild(col);
    });

    // Col extra para checkbox
    const extraCol = document.createElement('col');
    colgroup.appendChild(extraCol);
    tabla.appendChild(colgroup);

    // Crear thead
    const thead = document.createElement('thead');
    const trHead = document.createElement('tr');

    encabezados.forEach(encabezado => {
        const th = document.createElement('th');
        th.textContent = encabezado;
        trHead.appendChild(th);
    });

    const thSeleccionar = document.createElement('th');
    thSeleccionar.textContent = 'Seleccionar';
    trHead.appendChild(thSeleccionar);
    thead.appendChild(trHead);

    // Crear tbody
    const tbody = document.createElement('tbody');
    tbody.id = 'tabla-cuerpo';

    if (registros.length === 0) {
        const tr = document.createElement('tr');
        const td = document.createElement('td');
        td.colSpan = encabezados.length + 1;
        td.innerHTML = `
            <div style="text-align: center; padding: 30px;">
                <div style="font-size: 48px; margin-bottom: 15px;">📋</div>
                <div style="font-size: 16px; color: #666; font-weight: 500;">No se encontraron registros autorizados</div>
                <div style="font-size: 14px; color: #999; margin-top: 5px;">Intenta ajustar los filtros o verifica que haya registros aprobados</div>
            </div>
        `;
        tr.appendChild(td);
        tbody.appendChild(tr);
    } else {
        registros.forEach((registro, indexRegistro) => {
            const tr = document.createElement('tr');
            tr.dataset.index = indexRegistro;

            // Procesar cada celda del registro
            registro.forEach((valor, index) => {
                const td = document.createElement('td');

                // Si es la columna de estatus, aplicar clases especiales
                if (index === indiceEstatus) {
                    td.className = 'estatus-td';
                    const spanEstatus = document.createElement('span');
                    const valorLower = (valor || '').toLowerCase().replace(/\s+/g, '-');
                    spanEstatus.className = `estatus ${valorLower}`;
                    spanEstatus.textContent = valor || 'PENDIENTE';
                    td.appendChild(spanEstatus);
                } else {
                    td.textContent = valor || '';
                }

                tr.appendChild(td);
            });

            const vin = registro[indiceVIN];

            // Crear celda con checkbox
            const tdCheckbox = document.createElement('td');
            tdCheckbox.style.textAlign = 'center';

            const checkbox = document.createElement('input');
            checkbox.type = 'checkbox';
            checkbox.className = 'checkbox-registro';
            checkbox.dataset.vin = vin;
            checkbox.dataset.index = indexRegistro;

            checkbox.onchange = function () {
                manejarSeleccionCheckbox(this, vin, indexRegistro);
            };

            tdCheckbox.appendChild(checkbox);
            tr.appendChild(tdCheckbox);

            tbody.appendChild(tr);
        });

        console.log(`✓ Tabla renderizada con ${registros.length} registro(s) autorizado(s)`);
    }

    tabla.appendChild(thead);
    tabla.appendChild(tbody);

    // Actualizar el texto del botón "Seleccionar Todos"
    actualizarTextoBotonSeleccionar();
}

// Función para manejar la selección de checkbox
function manejarSeleccionCheckbox(checkbox, vin, index) {
    if (checkbox.checked) {
        console.log(`✓ Seleccionado - VIN: ${vin}, Índice: ${index}`);
    } else {
        console.log(`✗ Deseleccionado - VIN: ${vin}, Índice: ${index}`);
    }

    // Aquí puedes agregar lógica adicional para manejar la selección
    actualizarContadorSeleccionados();
    actualizarTextoBotonSeleccionar();
}

// Función para contar registros seleccionados
function actualizarContadorSeleccionados() {
    const checkboxes = document.querySelectorAll('.checkbox-registro:checked');
    const total = checkboxes.length;
    console.log(`Total seleccionados: ${total}`);
    return total;
}

// Función para obtener VINs seleccionados
function obtenerVinsSeleccionados() {
    const checkboxes = document.querySelectorAll('.checkbox-registro:checked');
    const vins = Array.from(checkboxes).map(cb => cb.dataset.vin);
    return vins;
}

// ============================================
// FUNCIONES DE BOTONES DE ACCIÓN
// ============================================

// 🔥 FUNCIÓN PARA SELECCIONAR/DESELECCIONAR TODOS
function toggleSeleccionarTodos() {
    const checkboxes = document.querySelectorAll('.checkbox-registro');

    if (checkboxes.length === 0) {
        alert('No hay registros para seleccionar');
        return;
    }

    const todosMarcados = Array.from(checkboxes).every(cb => cb.checked);

    checkboxes.forEach(cb => {
        cb.checked = !todosMarcados;
    });

    actualizarContadorSeleccionados();
    actualizarTextoBotonSeleccionar();

    console.log(`${todosMarcados ? '✗ Deseleccionados' : '✓ Seleccionados'} todos los registros (${checkboxes.length})`);
}

// Actualizar el texto del botón según el estado
function actualizarTextoBotonSeleccionar() {
    const boton = document.querySelector('.btn-seleccionar-todos');
    if (!boton) return;

    const checkboxes = document.querySelectorAll('.checkbox-registro');
    const todosMarcados = checkboxes.length > 0 && Array.from(checkboxes).every(cb => cb.checked);

    if (todosMarcados) {
        boton.innerHTML = '<i class="fas fa-times-circle"></i> Deseleccionar Todos';
    } else {
        boton.innerHTML = '<i class="fas fa-check-square"></i> Seleccionar Todos';
    }
}

// 🔥 FUNCIÓN PARA DESCARGAR LAYOUT (placeholder)
// 🔥 FUNCIÓN PARA DESCARGAR LAYOUT
function descargarLayout() {
    const vinsSeleccionados = obtenerVinsSeleccionados();

    if (vinsSeleccionados.length === 0) {
        alert('⚠️ Por favor, selecciona al menos un registro para descargar.');
        return;
    }

    console.log('📥 Preparando descarga de Layout para VINs:', vinsSeleccionados);

    // Obtener los datos completos de los registros seleccionados
    const registrosSeleccionados = obtenerDatosRegistrosSeleccionados();

    if (registrosSeleccionados.length === 0) {
        alert('⚠️ No se pudieron obtener los datos de los registros seleccionados.');
        return;
    }

    // Mostrar indicador de carga
    mostrarCargando();

    // Preparar datos para enviar al backend
    const datos = {
        registros: registrosSeleccionados,
        marca: window.globalmarca,
        sucursal: window.globalSucursal
    };

    console.log('📤 Enviando datos al servidor:', datos);

    // Realizar petición al servidor
    fetch('/Comisiones/ObtenerDatosLayoutNomina', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'X-Requested-With': 'XMLHttpRequest'
        },
        body: JSON.stringify(datos)
    })
        .then(response => {
            if (!response.ok) {
                throw new Error(`Error HTTP: ${response.status}`);
            }
            return response.json();
        })
        .then(data => {
            if (!data.success) {
                throw new Error(data.message || 'Error al obtener datos del layout');
            }

            if (!data.datos || data.datos.length === 0) {
                throw new Error('No se encontraron datos en ComisionesLayout para los registros seleccionados');
            }

            console.log('✓ Datos recibidos del servidor:', data.datos);

            // Generar y descargar Excel
            generarExcelLayout(data.datos);

            alert(`✓ Se descargaron ${data.datos.length} registro(s) exitosamente.`);

            // Limpiar selección después de descargar
            limpiarSeleccion();
        })
        .catch(error => {
            console.error('❌ Error al descargar layout:', error);
            alert(`❌ Error al descargar el layout: ${error.message}`);
        })
        .finally(() => {
            ocultarCargando();
        });
}

// 🔥 FUNCIÓN PARA GENERAR EXCEL SIN ENCABEZADOS
function generarExcelLayout(datos) {
    console.log('📊 Generando archivo Excel con', datos.length, 'registros');

    // 🔥 PREPARAR DATOS COMO ARRAY DE ARRAYS (sin encabezados)
    const datosFormateados = datos.map(registro => [
        registro.Personal || '',
        registro.Comision || 0,
        registro.FechaActual || '',
        registro.Unidad || 1,
        registro.Referencia || 'PORTAL ALDEN WEB',
        registro.CentroCostos || 'AN',
        registro.VIN || ''
    ]);

    console.log('📋 Datos formateados:', datosFormateados);

    // Crear libro de trabajo
    const wb = XLSX.utils.book_new();

    // 🔥 CREAR HOJA SIN ENCABEZADOS usando aoa_to_sheet
    const ws = XLSX.utils.aoa_to_sheet(datosFormateados);

    // Configurar el ancho de las columnas
    const columnWidths = [
        { wch: 12 }, // Personal
        { wch: 12 }, // Comision
        { wch: 12 }, // FechaActual
        { wch: 10 }, // Unidad
        { wch: 20 }, // Referencia
        { wch: 15 }, // CentroCostos
        { wch: 20 }  // VIN
    ];
    ws['!cols'] = columnWidths;

    // Agregar la hoja al libro
    XLSX.utils.book_append_sheet(wb, ws, 'Layout Nomina');

    // Generar nombre de archivo con fecha actual
    const fecha = new Date().toISOString().split('T')[0].replace(/-/g, '');
    const hora = new Date().toTimeString().split(' ')[0].replace(/:/g, '');
    const nombreArchivo = `Layout_Nomina_${fecha}_${hora}.xlsx`;

    // Descargar el archivo
    XLSX.writeFile(wb, nombreArchivo);

    console.log('✓ Archivo Excel generado y descargado:', nombreArchivo);
}

// 🔥 FUNCIÓN ACTUALIZADA - EXTRAE TODOS LOS CAMPOS NECESARIOS
// 🔥 FUNCIÓN CORREGIDA - MAPEO COMPLETO
function obtenerDatosRegistrosSeleccionados() {
    const checkboxes = document.querySelectorAll('.checkbox-registro:checked');
    const tabla = document.getElementById('tablaComisiones');
    const encabezados = Array.from(tabla.querySelectorAll('thead th'))
        .map(th => th.textContent.trim())
        .filter(h => h !== 'Seleccionar');

    const registros = [];

    // 🔥 MAPEO ACTUALIZADO - CON TODAS LAS VARIANTES
    const mapeoColumnas = {
        'EMPRESA': 'Empresa',
        'Empresa': 'Empresa',
        'SUCURSAL': 'Sucursal',
        'Sucursal': 'Sucursal',
        'EJERCICIO': 'Ejercicio',
        'Ejercicio': 'Ejercicio',
        'PERIODO': 'Periodo',
        'Periodo': 'Periodo',
        'VIN': 'VIN',
        'MOVIMIENTO': 'Movimiento',
        'Movimiento': 'Movimiento',
        'FOLIO': 'Folio',
        'Folio': 'Folio',
        'VENDEDOR': 'Personal',
        'Vendedor': 'Personal',
        'CONCEPTO': 'Concepto',
        'Concepto': 'Concepto',
        'C/CONCEPTO': 'Concepto',
        'COMISIÓN': 'Comision',     // ← Mayúsculas con tilde
        'Comisión': 'Comision',     // ← 🔥 AGREGAR ESTA LÍNEA (minúsculas con tilde)
        'COMISION': 'Comision',     // ← Mayúsculas sin tilde
        'Comision': 'Comision',     // ← Minúsculas sin tilde
        'ESTATUS': 'Estatus',
        'Estatus': 'Estatus'
    };

    checkboxes.forEach(checkbox => {
        const index = parseInt(checkbox.dataset.index);
        const fila = tabla.querySelector(`tbody tr[data-index="${index}"]`);

        if (fila) {
            const celdas = fila.querySelectorAll('td');
            const registro = {};

            for (let i = 0; i < celdas.length - 1; i++) {
                let nombreColumna = encabezados[i];
                let valor = celdas[i].textContent.trim();

                if (celdas[i].classList.contains('estatus-td')) {
                    const spanEstatus = celdas[i].querySelector('.estatus');
                    valor = spanEstatus ? spanEstatus.textContent.trim() : valor;
                }

                // 🔥 APLICAR MAPEO
                const nombreFinal = mapeoColumnas[nombreColumna] || nombreColumna;
                registro[nombreFinal] = valor;
            }

            // 🔥 LIMPIAR Y CONVERTIR COMISIÓN
            if (registro.Comision) {
                const valorOriginal = registro.Comision;
                const comisionLimpia = registro.Comision
                    .toString()
                    .replace(/[$,]/g, '')
                    .trim();

                registro.Comision = parseFloat(comisionLimpia) || 0;

                console.log(`🔧 Comisión convertida: "${valorOriginal}" → ${registro.Comision}`);
            } else {
                console.warn('⚠️ No se encontró campo "Comision" en el registro. Campos disponibles:', Object.keys(registro));
            }

            // 🔥 CONVERTIR EJERCICIO Y PERIODO
            if (registro.Ejercicio) {
                registro.Ejercicio = parseInt(registro.Ejercicio) || 0;
            }
            if (registro.Periodo) {
                registro.Periodo = parseInt(registro.Periodo) || 0;
            }

            if (!registro.VIN || registro.VIN === '') {
                console.warn('⚠️ Registro sin VIN detectado:', registro);
            } else {
                registros.push(registro);
            }
        }
    });

    console.log('📋 Datos extraídos y normalizados:', registros);
    console.log('📊 Total registros válidos:', registros.length);

    return registros;
}


// Función para limpiar la selección después de descargar
function limpiarSeleccion() {
    const checkboxes = document.querySelectorAll('.checkbox-registro:checked');
    checkboxes.forEach(cb => {
        cb.checked = false;
    });
    actualizarContadorSeleccionados();
    actualizarTextoBotonSeleccionar();
    console.log('✓ Selección limpiada');
}




// ============================================
// FUNCIONES AUXILIARES DE UI
// ============================================

// Mostrar indicador de carga
function mostrarCargando() {
    const contenedor = document.querySelector('.tabla');
    if (contenedor) {
        contenedor.innerHTML = `
            <div class="cargando" style="text-align: center; padding: 40px; color: #666;">
                <div style="font-size: 24px; margin-bottom: 10px;">⏳</div>
                <div>Cargando datos...</div>
            </div>
        `;
    }
}

// Ocultar indicador de carga
function ocultarCargando() {
    const cargando = document.querySelector('.cargando');
    if (cargando) {
        cargando.remove();
    }
}

// Mostrar mensaje de error
function mostrarError(mensaje) {
    const contenedor = document.querySelector('.tabla');
    if (contenedor) {
        contenedor.innerHTML = `
            <div class="error" style="text-align: center; padding: 40px; color: #d32f2f;">
                <div style="font-size: 24px; margin-bottom: 10px;">⚠️</div>
                <div><strong>Error:</strong> ${mensaje}</div>
            </div>
        `;
    }
    console.error('Error mostrado:', mensaje);
}

// Mostrar mensaje informativo
function mostrarMensajeInfo(mensaje) {
    console.log('ℹ️ Info:', mensaje);
}

// ============================================
// FUNCIONES ÚTILES ADICIONALES
// ============================================

// Función para exportar tabla a Excel (alternativa)
function exportarAExcel() {
    const vinsSeleccionados = obtenerVinsSeleccionados();

    if (vinsSeleccionados.length === 0) {
        alert('Por favor, selecciona al menos un registro para exportar.');
        return;
    }

    console.log('Exportando VINs:', vinsSeleccionados);
    // Aquí iría la lógica de exportación
}