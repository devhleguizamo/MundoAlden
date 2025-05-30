$(document).ready(function () {
    $.ajax({
        url: obtenerPosicionesUrl,
        method: 'GET',
        success: function (data) {
            // Ordenar por PTS, luego DG y luego GF (todos en orden descendente)
            data.sort(function (a, b) {
                if (b.PTS !== a.PTS) {
                    return b.PTS - a.PTS; // 1. Más puntos
                } else if (b.DG !== a.DG) {
                    return b.DG - a.DG;   // 2. Mayor diferencia de goles
                } else {
                    return b.GF - a.GF;   // 3. Más goles a favor
                }
            });


            let contenido = '';
            data.forEach(function (item, index) {
                contenido += `
                <tr>
                    <td>${index + 1}</td> <!-- Posición corregida por índice -->
                    <td>
                        <div class="equipo">
                            <img src="/IMAGENES/logos/${item.NOMBRE}.png" alt="${item.NOMBRE}" class="flag-icon">
                            <p>${item.NOMBRE}</p>
                        </div>
                    </td>
                    <td>${item.PJ}</td>
                    <td>${item.PG}</td>
                    <td>${item.PE}</td>
                    <td>${item.PP}</td>
                    <td>${item.GF}</td>
                    <td>${item.GC}</td>
                    <td>${item.DG}</td>
                    <td>${item.PTS}</td>
                </tr>`;
            });

            $('#tabla-posiciones-body').html(contenido);
        },
        error: function () {
            alert('Error al cargar la tabla de posiciones.');
        }
    });
});
