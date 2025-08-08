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
            Perfil: document.getElementById("perfil").value,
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
                const estatusClase = usuario.Estatus === 'ACTIVO' ? 'status-badge active' : 'status-badge inactive';

                tr.innerHTML = `
                    <td>${usuario.NumEmpleado}</td>
                    <td>${usuario.Nombre}</td>
                    <td>${usuario.Correo}</td>
                    <td>${usuario.Puesto}</td>
                    <td><span class="badge ${estatusClase}">${estatusTexto}</span></td>
                    <td class="actions">
                      <button class="btn btn-editar" onclick="editarUsuario('${usuario.Correo}')">Editar</button>
                      <button class="btn btn-baja" onclick="darDeBaja('${usuario.Correo}')">Baja</button>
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
                    const estatusClase = usuario.Estatus === 'ACTIVO' ? 'status-badge active' : 'status-badge inactive';

                    var row = `<tr>
                    <td>${usuario.NumEmpleado}</td>
                    <td>${usuario.Nombre}</td>
                    <td>${usuario.Correo}</td>
                    <td>${usuario.Puesto}</td>
                    <td><span class="badge ${estatusClase}">${estatusTexto}</span></td>
                    <td class="actions">
                      <button class="btn btn-editar" onclick="editarUsuario('${usuario.Correo}')">Editar</button>
                      <button class="btn btn-baja" onclick="darDeBaja('${usuario.Correo}')">Baja</button>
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





document.addEventListener('DOMContentLoaded', function () {
    const perfiles = ['CORPORATIVO', 'GG DD', 'GTE ADMIN', 'GTE AREA', 'ING SOPORTE', 'PLD', 'COLABORADOR'];
    const container = document.getElementById('perfiles-accesos');

    perfiles.forEach(perfil => {
        fetch(`/Adm/ObtenerAccesosPorPerfil?perfil=${encodeURIComponent(perfil)}`)
            .then(res => res.json())
            .then(data => {
                const perfilDiv = document.createElement('div');
                perfilDiv.classList.add('perfil-accesos');

                const titulo = document.createElement('h4');
                titulo.textContent = perfil;
                perfilDiv.appendChild(titulo);

                const lista = document.createElement('ul');

                data.forEach(acceso => {
                    const item = document.createElement('li');
                    const checkbox = document.createElement('input');
                    checkbox.type = 'checkbox';
                    checkbox.id = `${perfil}_${acceso.nombre}`;
                    checkbox.name = acceso.nombre;
                    checkbox.checked = acceso.activo;

                    // 📌 Evento para actualizar al marcar/desmarcar
                    checkbox.addEventListener('change', () => {
                        // deshabilitar para evitar dobles clicks
                        checkbox.disabled = true;

                        const params = new URLSearchParams();
                        params.append('perfil', perfil);
                        params.append('acceso', acceso.nombre);
                        params.append('activo', checkbox.checked ? 'true' : 'false');

                        fetch('/Adm/ActualizarAcceso', {
                            method: 'POST',
                            headers: {
                                'Content-Type': 'application/x-www-form-urlencoded; charset=UTF-8'
                            },
                            body: params.toString()
                        })
                            .then(res => res.json())
                            .then(resp => {
                                if (!resp || resp.success !== true) {
                                    const msg = resp && resp.message ? resp.message : 'Error desconocido al guardar.';
                                    alert('No se pudo actualizar: ' + msg);
                                    // revertir el checkbox
                                    checkbox.checked = !checkbox.checked;
                                } else {
                                    // opcional: mostrar un pequeño feedback visual (ej: animación o toast)
                                    // console.log('Acceso actualizado correctamente');
                                }
                            })
                            .catch(err => {
                                console.error('Error al actualizar acceso:', err);
                                alert('Error de conexión al actualizar acceso.');
                                checkbox.checked = !checkbox.checked;
                            })
                            .finally(() => {
                                checkbox.disabled = false;
                            });
                    });


                    const label = document.createElement('label');
                    label.setAttribute('for', checkbox.id);
                    label.textContent = acceso.nombre;

                    item.appendChild(checkbox);
                    item.appendChild(label);
                    lista.appendChild(item);
                });

                perfilDiv.appendChild(lista);
                container.appendChild(perfilDiv);
            })
            .catch(err => {
                console.error('Error al obtener accesos para el perfil', perfil, err);
            });
    });
});
