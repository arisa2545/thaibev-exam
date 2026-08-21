using ExamApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Question> Questions => Set<Question>();

    public DbSet<Choice> Choices => Set<Choice>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Question>(entity =>
        {
            entity.HasKey(q => q.Id);

            entity.Property(q => q.QuestionText)
                  .IsRequired()
                  .HasMaxLength(500);

            entity.Property(q => q.IsDeleted)
                  .HasDefaultValue(false);

            entity.Property(q => q.CreatedDate)
                  .IsRequired();

            entity.HasMany(q => q.Choices)
                  .WithOne(c => c.Question)
                  .HasForeignKey(c => c.QuestionId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(q => new { q.IsDeleted, q.Id });

            // ข้อที่ถูก soft delete จะไม่ถูกดึงมาในทุก query โดยอัตโนมัติ
            entity.HasQueryFilter(q => !q.IsDeleted);
        });

        modelBuilder.Entity<Choice>(entity =>
        {
            entity.HasKey(c => c.Id);

            entity.Property(c => c.ChoiceNo)
                  .IsRequired();

            entity.Property(c => c.ChoiceText)
                  .IsRequired()
                  .HasMaxLength(255);

            entity.HasIndex(c => c.QuestionId);

            // ให้สอดคล้องกับ filter ของ Question ไม่ให้ดึง choice ของข้อที่ลบแล้วขึ้นมา
            entity.HasQueryFilter(c => !c.Question!.IsDeleted);
        });
    }
}
