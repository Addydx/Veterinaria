const API_BASE = '/api';

// Navegación
function showSection(sectionName) {
    document.querySelectorAll('.section').forEach(section => {
        section.classList.remove('active');
    });
    document.getElementById(sectionName).classList.add('active');
}

// Dueños
async function cargarDueños() {
    const response = await fetch(`${API_BASE}/duenos`);
    const dueños = await response.json();
    
    const tabla = document.getElementById('tablaDueños');
    tabla.innerHTML = dueños.map(dueño => `
        <tr>
            <td>${dueño.id}</td>
            <td>${dueño.nombre}</td>
            <td>${dueño.telefono}</td>
            <td>${dueño.email}</td>
            <td>
                <button class="btn btn-sm btn-info" onclick="verMascotasDueño(${dueño.id})">Ver Mascotas</button>
            </td>
        </tr>
    `).join('');
}

// Mascotas
async function cargarMascotas() {
    const response = await fetch(`${API_BASE}/mascotas`);
    const mascotas = await response.json();
    
    const tabla = document.getElementById('tablaMascotas');
    tabla.innerHTML = mascotas.map(mascota => `
        <tr>
            <td>${mascota.id}</td>
            <td>${mascota.nombre}</td>
            <td>${mascota.obtenerTipo ? mascota.obtenerTipo() : mascota.tipo}</td>
            <td>${mascota.edad}</td>
            <td>${mascota.peso} kg</td>
            <td>${mascota.duenoId}</td>
            <td>
                <button class="btn btn-sm btn-warning" onclick="verHistorial(${mascota.id})">Historial</button>
            </td>
        </tr>
    `).join('');
}

// Formularios
function mostrarFormularioDueño() {
    document.getElementById('formDueño').style.display = 'block';
}

document.getElementById('formDueño').addEventListener('submit', async (e) => {
    e.preventDefault();
    
    const dueño = {
        nombre: document.getElementById('dueñoNombre').value,
        telefono: document.getElementById('dueñoTelefono').value,
        email: document.getElementById('dueñoEmail').value
    };
    
    await fetch(`${API_BASE}/duenos`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(dueño)
    });
    
    cargarDueños();
    cargarDuenosParaMascotas();
    e.target.reset();
    e.target.style.display = 'none';
});

// Inicialización
document.addEventListener('DOMContentLoaded', async () => {
    await cargarDueños();
    await cargarMascotas();
    await cargarDuenosParaMascotas();
    await cargarVeterinarios();
});

// Más funciones JavaScript para manejar el frontend...