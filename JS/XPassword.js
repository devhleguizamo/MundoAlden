document.querySelector('form').addEventListener('submit', async (event) => {
    event.preventDefault(); // Evitar el comportamiento por defecto del formulario

    const newPassword = document.getElementById('new-password').value;
    const confirmPassword = document.getElementById('confirm-password').value;
    const userEmail = document.getElementById('user-email').value; // Obtener el correo del campo oculto

    // Validación de longitud y coincidencia de contraseñas
    if (newPassword.length < 8 && newPassword !== confirmPassword) {
        alert('La contraseña debe tener al menos 8 caracteres y ambas contraseñas deben coincidir.');
        return;
    }

    if (newPassword.length < 8) {
        alert('La contraseña debe tener al menos 8 caracteres.');
        return;
    }

    if (newPassword !== confirmPassword) {
        alert('Las contraseñas no coinciden.');
        return;
    }

    try {
        const response = await fetch('/Acceso/RestablecerContrasena', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify({
                nuevaContrasena: newPassword,
                correo: userEmail // Enviar el correo junto con la contraseña
            }),
        });

        const data = await response.json();
        if (response.ok) {
            alert(data.mensaje || 'Contraseña restablecida con éxito.');
            window.location.href = '/Acceso/Login'; // Redirigir al login
        } else {
            alert(data.error || 'Ocurrió un error al restablecer la contraseña.');
        }
    } catch (error) {
        console.error('Error:', error);
        alert('Error de conexión al servidor.');
    }
});
