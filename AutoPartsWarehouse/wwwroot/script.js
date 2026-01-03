const apiBaseUrl = '/api'; // Относительный путь, так как статика там же

async function loadDeliveries() {
    try {
        const res = await fetch(`${apiBaseUrl}/deliveries`);
        if (!res.ok) throw new Error(res.status);
        const data = await res.json();

        const tbody = document.querySelector('#deliveriesTable tbody');
        tbody.innerHTML = '';

        if (data.length === 0) {
            tbody.innerHTML = '<tr><td colspan="5" style="text-align:center">Нет данных</td></tr>';
            return;
        }

        data.forEach(d => {
            const tr = document.createElement('tr');
            tr.innerHTML = `
                <td>${d.deliveryId}</td>
                <td>${new Date(d.deliveryDate).toLocaleString('ru-RU')}</td>
                <td>${d.status}</td>
                <td>${d.supplierName || '—'}</td>
                <td>
                    <button onclick="editDelivery(${d.deliveryId})">✏️</button>
                    <button class="delete" onclick="deleteDelivery(${d.deliveryId})">🗑️</button>
                </td>
            `;
            tbody.appendChild(tr);
        });
    } catch (err) {
        console.error(err);
        alert('Ошибка загрузки данных');
    }
}

async function loadSuppliers() {
    const res = await fetch(`${apiBaseUrl}/suppliers`);
    const data = await res.json();
    const select = document.getElementById('supplierId');
    select.innerHTML = '<option value="">Выберите поставщика...</option>';
    data.forEach(s => {
        const opt = document.createElement('option');
        opt.value = s.supplierId;
        opt.textContent = s.name;
        select.appendChild(opt);
    });
}

function showCreateForm() {
    document.getElementById('formTitle').textContent = 'Новая поставка';
    document.getElementById('formContainer').style.display = 'block';
    document.getElementById('deliveryId').value = '';
    document.getElementById('deliveryDate').value = new Date().toISOString().slice(0, 16);
    document.getElementById('status').value = 'Ожидается';
    document.getElementById('supplierId').value = '';
}

function hideForm() {
    document.getElementById('formContainer').style.display = 'none';
}

async function saveDelivery() {
    const id = document.getElementById('deliveryId').value;
    const dto = {
        deliveryDate: document.getElementById('deliveryDate').value,
        status: document.getElementById('status').value,
        supplierId: parseInt(document.getElementById('supplierId').value)
    };

    if (!dto.supplierId) {
        alert('Выберите поставщика!');
        return;
    }

    const method = id ? 'PUT' : 'POST';
    const url = id ? `${apiBaseUrl}/deliveries/${id}` : `${apiBaseUrl}/deliveries`;

    try {
        const res = await fetch(url, {
            method: method,
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(dto)
        });

        if (!res.ok) {
            const text = await res.text();
            throw new Error(text);
        }

        hideForm();
        loadDeliveries();
    } catch (err) {
        alert('Ошибка сохранения: ' + err.message);
    }
}

async function editDelivery(id) {
    const res = await fetch(`${apiBaseUrl}/deliveries/${id}`);
    const d = await res.json();

    document.getElementById('formTitle').textContent = 'Редактировать поставку';
    document.getElementById('formContainer').style.display = 'block';
    document.getElementById('deliveryId').value = d.deliveryId;
    document.getElementById('deliveryDate').value = d.deliveryDate.slice(0, 16); // format for input datetime-local
    document.getElementById('status').value = d.status;
    document.getElementById('supplierId').value = d.supplierId;
}

async function deleteDelivery(id) {
    if (!confirm('Удалить поставку?')) return;
    try {
        const res = await fetch(`${apiBaseUrl}/deliveries/${id}`, { method: 'DELETE' });
        if (!res.ok) {
            const text = await res.text();
            throw new Error(text);
        }
        loadDeliveries();
    } catch (err) {
        alert('Ошибка удаления: ' + err.message);
    }
}

// Инициализация
document.addEventListener('DOMContentLoaded', () => {
    loadDeliveries();
    loadSuppliers();
});