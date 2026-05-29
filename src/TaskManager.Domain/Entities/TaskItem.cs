using System;
using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Entities;

public class TaskItem
{    
    public int Id { get; private set; }
    public string Titulo { get; private set; } = string.Empty;
    public string? Descricao { get; private set; }
    public DateTime DataCriacao { get; private set; }
    public DateTime? DataConclusao { get; private set; }
    public TaskStatusEnum Status { get; private set; }
 
    protected TaskItem() { }
    
    public TaskItem(string titulo, string? descricao = null)
    {
        ValidarTitulo(titulo);

        Titulo = titulo;
        Descricao = descricao;
        DataCriacao = DateTime.UtcNow; 
        Status = TaskStatusEnum.Pendente;
    }
    
    public void AtualizarDetalhes(string titulo, string? descricao)
    {
        ValidarTitulo(titulo);
        
        Titulo = titulo;
        Descricao = descricao;
    }
    
    public void IniciarTarefa()
    {
        Status = TaskStatusEnum.EmProgresso;
    }

    public void ConcluirTarefa(DateTime dataConclusao)
    {
        if (dataConclusao < DataCriacao)
        {           
            throw new ArgumentException("A Data de Conclusão não pode ser anterior à Data de Criação.");
        }

        DataConclusao = dataConclusao;
        Status = TaskStatusEnum.Concluida;
    }
    
    private void ValidarTitulo(string titulo)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ArgumentException("O título da tarefa é obrigatório.");

        if (titulo.Length > 100)
            throw new ArgumentException("O título não pode ultrapassar 100 caracteres.");
    }
}