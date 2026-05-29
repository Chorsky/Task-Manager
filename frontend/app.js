const API_URL = 'http://localhost:5280/api/Tasks'; 

let modalInstancia = null;

document.addEventListener('DOMContentLoaded', () => {
    modalInstancia = new bootstrap.Modal(document.getElementById('taskModal'));
    carregarTarefas();
});

async function carregarTarefas(status = 'Todas') {
    try {        
        const url = status === 'Todas' ? API_URL : `${API_URL}/status/${status}`;
        
        const response = await fetch(url);
        const tarefas = await response.json();
        
        renderizarTarefas(tarefas);
    } catch (error) {
        console.error("Erro ao carregar tarefas:", error);
        alert("Não foi possível conectar à API.");
    }
}

function filtrarTarefas(status) {
    carregarTarefas(status);
}

function abrirModalCriacao() {
    document.getElementById('taskForm').reset();
    document.getElementById('taskId').value = '';
    document.getElementById('modalTitle').innerText = 'Nova Tarefa';
    modalInstancia.show();
}

function abrirModalEdicao(id, titulo, descricao) {
    document.getElementById('taskId').value = id;
    document.getElementById('titulo').value = titulo;
    document.getElementById('descricao').value = descricao === 'null' ? '' : descricao;
    document.getElementById('modalTitle').innerText = 'Editar Tarefa';
    modalInstancia.show();
}

async function salvarTarefa() {
    const id = document.getElementById('taskId').value;
    const titulo = document.getElementById('titulo').value;
    const descricao = document.getElementById('descricao').value;

    if (!titulo.trim()) {
        alert("O título é obrigatório!");
        return;
    }
    
    const payload = {
        titulo: titulo,
        descricao: descricao || null
    };

    const isEdicao = id !== '';
    const url = isEdicao ? `${API_URL}/${id}` : API_URL;
    const method = isEdicao ? 'PUT' : 'POST';

    try {
        const response = await fetch(url, {
            method: method,
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(payload)
        });

        if (response.ok) {
            modalInstancia.hide();
            carregarTarefas();
        } else {
            const error = await response.json();
            alert(`Erro: ${error.erro}`);
        }
    } catch (error) {
        console.error("Erro ao salvar:", error);
    }
}

async function iniciarTarefa(id) {
    try {
        const response = await fetch(`${API_URL}/${id}/iniciar`, { method: 'PATCH' });
        if (response.ok) carregarTarefas();
    } catch (error) { console.error("Erro ao iniciar:", error); }
}

async function concluirTarefa(id) {
    try {        
        const dataConclusao = new Date().toISOString(); 
        
        const response = await fetch(`${API_URL}/${id}/concluir`, {
            method: 'PATCH',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(dataConclusao)
        });
        
        if (response.ok) carregarTarefas();
        else alert("Erro ao concluir tarefa.");
    } catch (error) { console.error("Erro ao concluir:", error); }
}

async function deletarTarefa(id) {
    if (!confirm("Tem certeza que deseja excluir esta tarefa?")) return;

    try {
        const response = await fetch(`${API_URL}/${id}`, { method: 'DELETE' });
        if (response.ok) carregarTarefas();
    } catch (error) { console.error("Erro ao deletar:", error); }
}

function renderizarTarefas(tarefas) {
    const grid = document.getElementById('taskGrid');
    grid.innerHTML = '';

    if (tarefas.length === 0) {
        grid.innerHTML = '<div class="col-12 text-center text-muted mt-5">Nenhuma tarefa encontrada.</div>';
        return;
    }

    tarefas.forEach(t => {        
        let corBadge = 'bg-secondary';
        if (t.status === 'Pendente') corBadge = 'bg-warning text-dark';
        if (t.status === 'EmProgresso') corBadge = 'bg-info text-dark';
        if (t.status === 'Concluida') corBadge = 'bg-success';
        
        const dataCriacao = new Date(t.dataCriacao).toLocaleDateString('pt-BR');
        const dataFim = t.dataConclusao ? new Date(t.dataConclusao).toLocaleDateString('pt-BR') : '--';

        const cardHTML = `
            <div class="col-md-4">
                <div class="card task-card shadow-sm h-100">
                    <div class="card-body">
                        <div class="d-flex justify-content-between align-items-start mb-2">
                            <h5 class="card-title fw-bold mb-0">${t.titulo}</h5>
                            <span class="badge ${corBadge}">${t.status}</span>
                        </div>
                        <p class="card-text text-muted small desc-text">${t.descricao || 'Sem descrição.'}</p>
                        
                        <div class="small text-muted mb-3">
                            <div><small><strong>Criada:</strong> ${dataCriacao}</small></div>
                            <div><small><strong>Concluída:</strong> ${dataFim}</small></div>
                        </div>

                        <div class="d-flex gap-2">
                            ${t.status === 'Pendente' ? `<button class="btn btn-sm btn-outline-info flex-grow-1" onclick="iniciarTarefa(${t.id})">Iniciar</button>` : ''}
                            ${t.status === 'EmProgresso' ? `<button class="btn btn-sm btn-success flex-grow-1" onclick="concluirTarefa(${t.id})">Concluir</button>` : ''}
                        </div>
                    </div>
                    <div class="card-footer bg-transparent border-top-0 d-flex justify-content-end gap-2 pb-3">
                        <button class="btn btn-sm btn-light text-primary" onclick="abrirModalEdicao(${t.id}, '${t.titulo.replace(/'/g, "\\'")}', '${t.descricao ? t.descricao.replace(/'/g, "\\'") : ''}')">Editar</button>
                        <button class="btn btn-sm btn-light text-danger" onclick="deletarTarefa(${t.id})">Excluir</button>
                    </div>
                </div>
            </div>
        `;
        grid.innerHTML += cardHTML;
    });
}