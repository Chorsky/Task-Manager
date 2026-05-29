using Microsoft.AspNetCore.Mvc;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Interfaces;

namespace TaskManager.API.Controllers;

// 1. DTOs: Representam estritamente o que o cliente (Frontend/Postman) precisa enviar
public record CriarTarefaDto(string Titulo, string? Descricao);
public record AtualizarTarefaDto(string Titulo, string? Descricao);

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskRepository _repository;

    public TasksController(ITaskRepository repository)
    {
        _repository = repository;
    }

    // GET: api/tasks
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var tasks = await _repository.GetAllAsync();
        return Ok(tasks); // Retorna 200 OK
    }

    // GET: api/tasks/5
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var task = await _repository.GetByIdAsync(id);
        
        if (task == null) 
            return NotFound(new { mensagem = "Tarefa não encontrada." }); // Retorna 404

        return Ok(task);
    }

    // GET: api/tasks/status/Pendente
    [HttpGet("status/{status}")]
    public async Task<IActionResult> GetByStatus(TaskStatusEnum status)
    {
        var tasks = await _repository.GetByStatusAsync(status);
        return Ok(tasks);
    }

    // POST: api/tasks
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CriarTarefaDto dto)
    {
        try
        {
            // Usamos o construtor da nossa Entidade que já possui as validações
            var novaTarefa = new TaskItem(dto.Titulo, dto.Descricao);
            
            await _repository.AddAsync(novaTarefa);
            
            // Retorna 201 Created apontando para a rota de GetById
            return CreatedAtAction(nameof(GetById), new { id = novaTarefa.Id }, novaTarefa);
        }
        catch (ArgumentException ex)
        {
            // Captura as exceções disparadas pelo Domínio (Ex: "Título é obrigatório")
            return BadRequest(new { erro = ex.Message }); // Retorna 400
        }
    }

    // PUT: api/tasks/5 (Atualiza título e descrição)
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] AtualizarTarefaDto dto)
    {
        try
        {
            var task = await _repository.GetByIdAsync(id);
            if (task == null) 
                return NotFound(new { mensagem = "Tarefa não encontrada." });

            task.AtualizarDetalhes(dto.Titulo, dto.Descricao);
            await _repository.UpdateAsync(task);

            return Ok(task);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    // PATCH: api/tasks/5/iniciar (Muda status para Em Progresso)
    [HttpPatch("{id:int}/iniciar")]
    public async Task<IActionResult> Iniciar(int id)
    {
        var task = await _repository.GetByIdAsync(id);
        if (task == null) 
            return NotFound(new { mensagem = "Tarefa não encontrada." });

        task.IniciarTarefa();
        await _repository.UpdateAsync(task);

        return Ok(task);
    }

    // PATCH: api/tasks/5/concluir (Conclui a tarefa e passa a data)
    [HttpPatch("{id:int}/concluir")]
    public async Task<IActionResult> Concluir(int id, [FromBody] DateTime dataConclusao)
    {
        try
        {
            var task = await _repository.GetByIdAsync(id);
            if (task == null) 
                return NotFound(new { mensagem = "Tarefa não encontrada." });

            // Aqui a nossa regra de negócio valida se a data não é menor que a de criação
            task.ConcluirTarefa(dataConclusao);
            await _repository.UpdateAsync(task);

            return Ok(task);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { erro = ex.Message }); // Retorna 400 se a data for inválida
        }
    }

    // DELETE: api/tasks/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await _repository.GetByIdAsync(id);
        if (task == null) 
            return NotFound(new { mensagem = "Tarefa não encontrada." });

        await _repository.DeleteAsync(id);
        
        return NoContent(); // Retorna 204 No Content (Padrão correto para exclusão)
    }
}