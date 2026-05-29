using Microsoft.AspNetCore.Mvc;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Interfaces;

namespace TaskManager.API.Controllers;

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
    
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var tasks = await _repository.GetAllAsync();
        return Ok(tasks); // Retorna 200 OK
    }
    
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var task = await _repository.GetByIdAsync(id);
        
        if (task == null) 
            return NotFound(new { mensagem = "Tarefa não encontrada." }); 

        return Ok(task);
    }
    
    [HttpGet("status/{status}")]
    public async Task<IActionResult> GetByStatus(TaskStatusEnum status)
    {
        var tasks = await _repository.GetByStatusAsync(status);
        return Ok(tasks);
    }
    
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CriarTarefaDto dto)
    {
        try
        {            
            var novaTarefa = new TaskItem(dto.Titulo, dto.Descricao);
            
            await _repository.AddAsync(novaTarefa);            
            
            return CreatedAtAction(nameof(GetById), new { id = novaTarefa.Id }, novaTarefa);
        }
        catch (ArgumentException ex)
        {            
            return BadRequest(new { erro = ex.Message }); // Retorna 400
        }
    }
    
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
    
    [HttpPatch("{id:int}/concluir")]
    public async Task<IActionResult> Concluir(int id, [FromBody] DateTime dataConclusao)
    {
        try
        {
            var task = await _repository.GetByIdAsync(id);
            if (task == null) 
                return NotFound(new { mensagem = "Tarefa não encontrada." });
            
            task.ConcluirTarefa(dataConclusao);
            await _repository.UpdateAsync(task);

            return Ok(task);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { erro = ex.Message }); 
        }
    }
    
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await _repository.GetByIdAsync(id);
        if (task == null) 
            return NotFound(new { mensagem = "Tarefa não encontrada." });

        await _repository.DeleteAsync(id);
        
        return NoContent();
    }
}