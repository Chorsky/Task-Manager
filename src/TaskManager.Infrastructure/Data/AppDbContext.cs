using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums; // Adicione isso se o Enum estiver em outro namespace

namespace TaskManager.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<TaskItem> Tasks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<TaskItem>(entity =>
        {
            
            entity.ToTable("Tasks");

            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Titulo)
                  .IsRequired()
                  .HasMaxLength(100);
            
            entity.Property(e => e.Descricao)
                  .IsRequired(false)
                  .HasColumnType("nvarchar(max)"); 
            
            entity.Property(e => e.DataCriacao)
                  .IsRequired()
                  .HasDefaultValueSql("GETDATE()");
            
            entity.Property(e => e.DataConclusao)
                  .IsRequired(false);

            entity.Property(e => e.Status)
                  .IsRequired()
                  .HasConversion<string>(); 
                              
            entity.HasCheckConstraint("CK_Task_DataConclusao", "[DataConclusao] IS NULL OR [DataConclusao] >= [DataCriacao]");
        });
    }
}