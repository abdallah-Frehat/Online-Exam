using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace OnlineExam.UI.DBEntities;

public partial class HopeOnlineExamContext : DbContext
{
    public HopeOnlineExamContext()
    {
    }

    public HopeOnlineExamContext(DbContextOptions<HopeOnlineExamContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<Nationality> Nationalities { get; set; }

    public virtual DbSet<Question> Questions { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<StudentQuestion> StudentQuestions { get; set; }

    public virtual DbSet<Teacher> Teachers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=TalentPC002;Database=HopeOnlineExam;Trusted_Connection=True; User Id=sa;password=P@ssw0rd;Integrated Security=False;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(e => e.CoursesId);

            entity.Property(e => e.CoursesName).HasMaxLength(50);
        });

        modelBuilder.Entity<Nationality>(entity =>
        {
            entity.ToTable("Nationality");

            entity.Property(e => e.NationalityName).HasMaxLength(50);
        });

        modelBuilder.Entity<Question>(entity =>
        {
            entity.Property(e => e.Answer01).HasMaxLength(50);
            entity.Property(e => e.Answer02).HasMaxLength(50);
            entity.Property(e => e.Answer03).HasMaxLength(50);
            entity.Property(e => e.CorrectAnswer).HasMaxLength(50);
            entity.Property(e => e.Mark).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.QuestionName).HasMaxLength(100);

            entity.HasOne(d => d.Teacher).WithMany(p => p.Questions)
                .HasForeignKey(d => d.TeacherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Questions_Teachers");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.StundentId);

            entity.Property(e => e.FullName).HasMaxLength(50);
            entity.Property(e => e.Mobile).HasMaxLength(10);

            entity.HasOne(d => d.Nationality).WithMany(p => p.Students)
                .HasForeignKey(d => d.NationalityId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Students_Nationality");
        });

        modelBuilder.Entity<StudentQuestion>(entity =>
        {
            entity.Property(e => e.Answer).HasMaxLength(50);

            entity.HasOne(d => d.Question).WithMany(p => p.StudentQuestions)
                .HasForeignKey(d => d.QuestionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentQuestions_Questions");

            entity.HasOne(d => d.Student).WithMany(p => p.StudentQuestions)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentQuestions_Students");
        });

        modelBuilder.Entity<Teacher>(entity =>
        {
            entity.Property(e => e.TeacherName).HasMaxLength(50);

            entity.HasOne(d => d.Course).WithMany(p => p.Teachers)
                .HasForeignKey(d => d.CourseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Teachers_Courses");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
