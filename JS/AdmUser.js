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
                    <td>${usuario.Nombre}</td>
                    <td>${usuario.Correo}</td>
                    <td>${usuario.Puesto}</td>
                    <td><span class="badge ${estatusClase}">${estatusTexto}</span></td>
                    <td class="actions">
                        <button onclick="editarUsuario('${usuario.Correo}')">Editar</button>
                        <button onclick="darDeBaja('${usuario.Nombre}')">Dar de Baja</button>
                    </td>
                `;

                tbody.appendChild(tr);
            });
        })
        .catch(error => console.error('Error al obtener usuarios:', error));
});


















function editarUsuario(correo) {
    fetch(`/Adm/ObtenerUsuarioPorNombre?correo=${encodeURIComponent(correo)}`)
        .then(response => response.json())
        .then(response => {
            if (response.success) {
                const usuario = response.data;
                document.getElementById("usuarioOriginal").value = usuario.Nombre;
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
        NombreOriginal: document.getElementById("usuarioOriginal").value,
        Nombre: document.getElementById("editarNombre").value,
        Correo: document.getElementById("editarCorreo").value,
        Puesto: document.getElementById("editarPuesto").value,
        Estatus: document.getElementById("editarEstatus").value
    };

    fetch('/Adm/ActualizarUsuario', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(usuario)
    })
        .then(response => {
            if (response.ok) {
                cerrarModalEditar();
                location.reload();
            } else {
                console.error("Error al actualizar el usuario");
            }
        });
});





function darDeBaja(nombre) {
    alert("Dar de baja a: " + nombre);
    // Aquí va tu lógica para dar de baja
}
