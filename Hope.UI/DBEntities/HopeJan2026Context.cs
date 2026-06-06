using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Hope.UI.DBEntities;

public partial class HopeJan2026Context : DbContext
{
    public HopeJan2026Context()
    {
    }

    public HopeJan2026Context(DbContextOptions<HopeJan2026Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Class> Classes { get; set; }

    public virtual DbSet<Country> Countries { get; set; }

    public virtual DbSet<Login> Logins { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<StudentTeacher> StudentTeachers { get; set; }

    public virtual DbSet<Teacher> Teachers { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=TalentPC002;Database=HopeJan2026;Trusted_Connection=True; User Id=sa;password=P@ssw0rd;Integrated Security=False;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Class>(entity =>
        {
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Country>(entity =>
        {
            entity.ToTable("Country");

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Login>(entity =>
        {
            entity.ToTable("Login");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.UserName).HasMaxLength(50);

            entity.HasOne(d => d.Student).WithMany(p => p.Logins)
                .HasForeignKey(d => d.StudentId)
                .HasConstraintName("FK_Login_Student");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.ToTable("Student");

            entity.Property(e => e.Email).HasMaxLength(50);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.NationalNumber).HasMaxLength(10);
            entity.Property(e => e.Username).HasMaxLength(50);

            entity.HasOne(d => d.Country).WithMany(p => p.Students)
                .HasForeignKey(d => d.CountryId)
                .HasConstraintName("FK_Student_Country");
        });

        modelBuilder.Entity<StudentTeacher>(entity =>
        {
            entity.ToTable("StudentTeacher");

            entity.HasOne(d => d.Student).WithMany(p => p.StudentTeachers)
                .HasForeignKey(d => d.StudentId)
                .HasConstraintName("FK_StudentTeacher_Student");

            entity.HasOne(d => d.Teacher).WithMany(p => p.StudentTeachers)
                .HasForeignKey(d => d.TeacherId)
                .HasConstraintName("FK_StudentTeacher_Teacher");
        });

        modelBuilder.Entity<Teacher>(entity =>
        {
            entity.ToTable("Teacher");

            entity.Property(e => e.FullName).HasMaxLength(50);
            entity.Property(e => e.Mobile).HasMaxLength(50);
            entity.Property(e => e.Subject).HasMaxLength(50);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(e => e.Email).HasMaxLength(50);
            entity.Property(e => e.FirstName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.Mobile)
                .IsRequired()
                .HasMaxLength(10);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
