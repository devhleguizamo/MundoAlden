function mostrarSeccion(id) {
    // Ocultar todas las secciones
    document.querySelectorAll('.section').forEach(sec => sec.classList.remove('active'));

    // Mostrar la sección activa
    document.getElementById(id).classList.add('active');

    // Quitar clase activa de todos los links
    document.querySelectorAll('.nav-link').forEach(link => link.classList.remove('active'));

    // Agregar clase activa al link correspondiente
    document.querySelectorAll('.nav-link').forEach(link => {
        if (link.getAttribute('onclick').includes(id)) {
            link.classList.add('active');
        }
    });
}




document.addEventListener("DOMContentLoaded", () => {
    const form = document.getElementById("formCrearUsuario");
    form.addEventListener("submit", function (e) {
        e.preventDefault();

        const datos = {
            NumEmpleado: document.getElementById("numEmpleado").value,
            Nombre: document.getElementById("nombre").value,
            Empresa: document.getElementById("empresa").value,
            Sucursal: document.getElementById("sucursal").value,
            Correo: document.getElementById("correo").value,
            Rol: document.getElementById("rol").value,
            Puesto: document.getElementById("puesto").value,
            NSS: document.getElementById("nss").value,
            CURP: document.getElementById("curp").value,
            IdJefe: document.getElementById("idJefe").value,
            NombreJefe: document.getElementById("nombreJefe").value
        };

        fetch("/Adm/CrearUsuario", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(datos)
        })
            .then(response => {
                if (!response.ok) {
                    throw new Error("Error al guardar el usuario.");
                }
                return response.json();
            })
            .then(data => {
                alert("✅ Usuario creado correctamente.");
                form.reset();
            })
            .catch(error => {
                alert("❌ Ocurrió un error: " + error.message);
            });
    });
});


// OBTENER LISTA DE USUARIOS
document.addEventListener("DOMContentLoaded", function () {
    fetch('/Adm/ObtenerUsuarios')
        .then(response => response.json())
        .then(data => {
            const tbody = document.querySelector("#usuarios tbody");
            tbody.innerHTML = "";

            data.forEach(usuario => {
                const tr = document.createElement("tr");

                const estatusTexto = usuario.Estatus === 'ACTIVO' ? 'ACTIVO' : 'Baja';
                const estatusClase = usuario.Estatus === 'ACTIVO' ? 'badge-verde' : 'badge-rojo';

                tr.innerHTML = `
                    <td>${usuario.NumEmpleado}</td>
                    <td>${usuario.Nombre}</td>
                    <td>${usuario.Correo}</td>
                    <td>${usuario.Puesto}</td>
                    <td><span class="badge ${estatusClase}">${estatusTexto}</span></td>
                    <td class="actions">
                        <button onclick="editarUsuario('${usuario.Correo}')">Editar</button>
                        <button onclick="darDeBaja('${usuario.Correo}')">Dar de Baja</button>
                    </td>
                `;

                tbody.appendChild(tr);
            });
        })
        .catch(error => console.error('Error al obtener usuarios:', error));
});

















// EDITAR DATOS DE USUARIO
function editarUsuario(correo) {
    fetch(`/Adm/ObtenerUsuarioPorNombre?correo=${encodeURIComponent(correo)}`)
        .then(response => response.json())
        .then(response => {
            if (response.success) {
                const usuario = response.data;
                document.getElementById("usuarioOriginal").value = usuario.Correo;
                document.getElementById("editarNumEmpleado").value = usuario.NumEmpleado;
                document.getElementById("editarNombre").value = usuario.Nombre;
                document.getElementById("editarEmpresa").value = usuario.Empresa;
                document.getElementById("editarSucursal").value = usuario.Sucursal;
                document.getElementById("editarCorreo").value = usuario.Correo;
                document.getElementById("editarRol").value = usuario.Rol;
                document.getElementById("editarPuesto").value = usuario.Puesto;
                document.getElementById("editarNSS").value = usuario.NSS;
                document.getElementById("editarCURP").value = usuario.CURP;
                document.getElementById("editarIdJefe").value = usuario.IdJefe;
                document.getElementById("editarNombreJefe").value = usuario.Nombre_Jefe;
                document.getElementById("editarEstatus").value = usuario.Estatus;

                document.getElementById("modalEditarUsuario").style.display = "block";
            } else {
                alert("No se encontró el usuario.");
            }
        })
        .catch(error => console.error('Error al obtener usuario:', error));
}

function cerrarModalEditar() {
    document.getElementById("modalEditarUsuario").style.display = "none";
}

document.getElementById("formEditarUsuario").addEventListener("submit", function (e) {
    e.preventDefault();

    const usuario = {
        CorreoE: document.getElementById("usuarioOriginal").value,
        NumEmpleado: document.getElementById("editarNumEmpleado").value,
        Nombre: document.getElementById("editarNombre").value,
        Empresa: document.getElementById("editarEmpresa").value,
        Sucursal: document.getElementById("editarSucursal").value,
        Correo: document.getElementById("editarCorreo").value,
        Rol: document.getElementById("editarRol").value,
        Puesto: document.getElementById("editarPuesto").value,
        NSS: document.getElementById("editarNSS").value,
        CURP: document.getElementById("editarCURP").value,
        IdJefe: document.getElementById("editarIdJefe").value,
        Nombre_Jefe: document.getElementById("editarNombreJefe").value,
        Estatus: document.getElementById("editarEstatus").value
    };

    fetch('/Adm/ActualizarUsuario', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(usuario)
    })
        .then(response => response.json())
        .then(response => {
            if (response.success) {
                alert("Usuario actualizado correctamente.");
                cerrarModalEditar();
                location.reload();
            } else {
                alert(response.message || "zError al actualizar el usuario.");
            }
        })
        .catch(error => console.error('Error al actualizar usuario:', error));
});




// DAR DE BAJA USUARIO
function darDeBaja(correo) {
    if (!confirm(`¿Deseas dar de baja al usuario con correo: ${correo}?`)) return;

    fetch('/Adm/DarDeBajaUsuario', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify({ Correo: correo })
    })
        .then(response => response.json())
        .then(response => {
            if (response.success) {
                alert("Usuario dado de baja correctamente.");
                location.reload();
            } else {
                alert(response.message || "Error al dar de baja el usuario.");
            }
        })
        .catch(error => console.error('Error al dar de baja usuario:', error));
}





// FILTRAR USUARIOS
function filtrarUsuarios() {
    var nombre = document.getElementById('filtroNombre').value;
    var correo = document.getElementById('filtroCorreo').value;
    var estatus = document.getElementById('filtroEstatus').value;

    fetch('/Adm/FiltrarUsuarios', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify({ nombre: nombre, correo: correo, estatus: estatus })
    })
        .then(response => response.json())
        .then(data => {
            var tbody = document.getElementById('tbodyUsuarios');
            tbody.innerHTML = '';

            if (data.length > 0) {
                data.forEach(usuario => {
                    const estatusTexto = usuario.Estatus === 'ACTIVO' ? 'ACTIVO' : 'BAJA';
                    const estatusClase = usuario.Estatus === 'ACTIVO' ? 'badge-verde' : 'badge-rojo';

                    var row = `<tr>
                    <td>${usuario.NumEmpleado}</td>
                    <td>${usuario.Nombre}</td>
                    <td>${usuario.Correo}</td>
                    <td>${usuario.Puesto}</td>
                    <td><span class="badge ${estatusClase}">${estatusTexto}</span></td>
                    <td class="actions">
                        <button onclick="editarUsuario('${usuario.Correo}')">Editar</button>
                        <button onclick="darDeBaja('${usuario.Correo}')">Dar de Baja</button>
                    </td>
                </tr>`;

                    tbody.innerHTML += row;
                });
            } else {
                tbody.innerHTML = '<tr><td colspan="6">No se encontraron usuarios</td></tr>';
            }
        })
        .catch(error => console.error('Error al filtrar usuarios:', error));
}













// Lista de módulos de accesos
const modulos = [
    "Accs_Inv", "Accs_Asis", "Accs_Vaca", "Accs_Reser", "Accs_Fis", "Accs_BI", "Accs_Tickets", "Accs_PLD", "Accs_BP", "Accs_PP",
    "Accs_BT", "Accs_DGK", "Accs_PLP", "Accs_RConsj", "Accs_AdmUser", "Accs_CDF", "Accs_ReAdm", "Accs_ReCom", "Accs_ReGes", "Accs_ReTI",
    "Accs_RCM", "Accs_RCD", "Accs_ERI", "Accs_PPS", "Accs_ERH", "Accs_AVG", "Accs_GP", "Accs_CxCDA", "Accs_CxCC", "Accs_CxPDA",
    "Accs_CxPC", "Accs_RM", "Accs_IDA", "Accs_IDF", "Accs_DG", "Accs_NMA", "Accs_PAI", "Accs_II", "Accs_IPA", "Accs_LIC",
    "Accs_RDD", "Accs_PRE_PLD", "Accs_LIST_NEGRAS", "Accs_PRV", "Accs_BVD", "Accs_BVF", "Accs_FUT"
];

// Al cargar la página, cargar usuarios y render de checkboxes
document.addEventListener('DOMContentLoaded', function () {
    cargarListaUsuarios();
    renderCheckboxes();
});

function cargarListaUsuarios() {
    fetch('/Adm/ObtenerUsuarios')
        .then(response => {
            if (!response.ok) {
                throw new Error('Error en la respuesta del servidor');
            }
            return response.json();
        })
        .then(data => {
            var lista = document.getElementById('listaUsuarios');
            lista.innerHTML = '';

            if (Array.isArray(data) && data.length > 0) {
                data.forEach(usuario => {
                    var li = document.createElement('li');
                    li.textContent = usuario.Nombre;
                    li.dataset.correo = usuario.Correo;
                    li.dataset.numempleado = usuario.NumEmpleado;
                    li.classList.add('usuario-item');
                    li.onclick = function () {
                        seleccionarUsuario(this.dataset.correo, this.textContent, this.dataset.numempleado);
                    };
                    lista.appendChild(li);
                });
            } else {
                lista.innerHTML = '<li>No hay usuarios disponibles</li>';
            }
        })
        .catch(error => {
            console.error('Error al cargar usuarios:', error);
            var lista = document.getElementById('listaUsuarios');
            lista.innerHTML = '<li>Error al cargar usuarios</li>';
        });
}

// Render inicial de checkboxes de accesos
function renderCheckboxes() {
    let contenedor = document.getElementById("accesos-checkboxes");
    contenedor.innerHTML = "";
    modulos.forEach(modulo => {
        contenedor.innerHTML += `
            <label>
                <input type="checkbox" id="${modulo}"> ${modulo.replace("Accs_", "").replace(/_/g, " ")}
            </label><br>
        `;
    });
}

// Al seleccionar un usuario, cargar sus accesos
function seleccionarUsuario(correo, nombre, numEmpleado) {
    // Opcional: mostrar el usuario seleccionado en el panel
    document.getElementById("usuarioSeleccionado").textContent = `Accesos de: ${nombre} (${numEmpleado})`;

    // Limpiar todos los checkboxes primero
    modulos.forEach(modulo => {
        let checkbox = document.getElementById(modulo);
        if (checkbox) {
            checkbox.checked = false;
        }
    });

    // Cargar accesos desde el servidor
    fetch(`/Adm/ObtenerAccesosUsuario?correo=${encodeURIComponent(correo)}`)
        .then(response => response.json())
        .then(accesos => {
            modulos.forEach(modulo => {
                let checkbox = document.getElementById(modulo);
                if (checkbox) {
                    checkbox.checked = accesos[modulo] === true;
                }
            });
        })
        .catch(error => console.error('Error al obtener accesos:', error));
}
