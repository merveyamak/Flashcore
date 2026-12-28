using Flashcore.Core.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Flashcore.Data.Context;

public class AppDbContext : IdentityDbContext<AppUser, AppRole, int>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Tablolarımızı tanımlıyoruz
    public DbSet<Exam> Exams { get; set; }
    public DbSet<Lesson> Lessons { get; set; }
    public DbSet<Topic> Topics { get; set; }
    public DbSet<FlashCard> FlashCards { get; set; }
    public DbSet<FlashCardExam> FlashCardExams { get; set; }
    public DbSet<FlashCardProgress> FlashCardProgresses { get; set; }
    public DbSet<UserCardProgress> UserCardProgresses { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        base.OnModelCreating(modelBuilder);

        // Fluent API: İlişkileri ve kısıtlamaları burada netleştiriyoruz

        // Topic - Lesson ilişkisi (1-N)
        modelBuilder.Entity<Topic>()
            .HasOne(t => t.Lesson)
            .WithMany(l => l.Topics)
            .HasForeignKey(t => t.LessonId);

        // FlashCard - Topic ilişkisi (1-N)
        modelBuilder.Entity<FlashCard>()
            .HasOne(f => f.Topic)
            .WithMany()
            .HasForeignKey(f => f.TopicId);

        modelBuilder.Entity<UserCardProgress>()
            .HasIndex(progress => new { progress.AppUserId, progress.FlashCardId })
            .IsUnique();

        // Sınav (Exam) ve Ders (Lesson) arasındaki Çoka-Çok İlişki Yapılandırması
        modelBuilder.Entity<Lesson>()
            .HasMany(l => l.Exams)
            .WithMany(e => e.Lessons)
            .UsingEntity<Dictionary<string, object>>(
                "ExamLessons", // Veritabanında oluşacak köprü tablonun adı
                j => j.HasOne<Exam>().WithMany().HasForeignKey("ExamId").OnDelete(DeleteBehavior.Cascade),
                j => j.HasOne<Lesson>().WithMany().HasForeignKey("LessonId").OnDelete(DeleteBehavior.Cascade)
            );

        base.OnModelCreating(modelBuilder);
    }
}