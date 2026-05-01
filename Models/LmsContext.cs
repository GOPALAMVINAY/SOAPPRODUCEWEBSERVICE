using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SOAPPRODUCEWEBSERVICE.Models;

public partial class LmsContext : DbContext
{
    public LmsContext()
    {
    }

    public LmsContext(DbContextOptions<LmsContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CourseMaterial> CourseMaterials { get; set; }

    public virtual DbSet<Coursemaster> Coursemasters { get; set; }

    public virtual DbSet<Studentmaster> Studentmasters { get; set; }

    public virtual DbSet<Testmaster> Testmasters { get; set; }

    public virtual DbSet<Testquestion> Testquestions { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=localhost;Initial Catalog=LMS;Integrated Security=True;Encrypt=False;Trust Server Certificate=true;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CourseMaterial>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__CourseMa__3213E83F0EE4109C");

            entity.ToTable("CourseMaterial");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Fkcourseid).HasColumnName("fkcourseid");
            entity.Property(e => e.Material)
                .HasColumnType("text")
                .HasColumnName("material");
            entity.Property(e => e.Modulename)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("modulename");
            entity.Property(e => e.Refpdfpath)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("refpdfpath");

            entity.HasOne(d => d.Fkcourse).WithMany(p => p.CourseMaterials)
                .HasForeignKey(d => d.Fkcourseid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CourseMaterial_CourseMaster");
        });

        modelBuilder.Entity<Coursemaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__coursema__3213E83F3F5BAC20");

            entity.ToTable("coursemaster");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Coursename)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("coursename");
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("description");
            entity.Property(e => e.Duration).HasColumnName("duration");
            entity.Property(e => e.Modules)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("modules");
        });

        modelBuilder.Entity<Studentmaster>(entity =>
        {
            entity.ToTable("studentmaster");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Address)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("address");
            entity.Property(e => e.City)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("city");
            entity.Property(e => e.Dob).HasColumnName("dob");
            entity.Property(e => e.Emailid)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("emailid");
            entity.Property(e => e.Fkcourseid).HasColumnName("fkcourseid");
            entity.Property(e => e.Gender).HasColumnName("gender");
            entity.Property(e => e.Mobile)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("mobile");
            entity.Property(e => e.Password)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("password");
            entity.Property(e => e.Photo)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("photo");
            entity.Property(e => e.State)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("state");
            entity.Property(e => e.Studname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("studname");

            entity.HasOne(d => d.Fkcourse).WithMany(p => p.Studentmasters)
                .HasForeignKey(d => d.Fkcourseid)
                .HasConstraintName("FK_studentmaster_coursemaster");
        });

        modelBuilder.Entity<Testmaster>(entity =>
        {
            entity.ToTable("testmaster");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Duration).HasColumnName("duration");
            entity.Property(e => e.Fkcourseid).HasColumnName("fkcourseid");
            entity.Property(e => e.Testname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("testname");
            entity.Property(e => e.Totalquestions).HasColumnName("totalquestions");

            entity.HasOne(d => d.Fkcourse).WithMany(p => p.Testmasters)
                .HasForeignKey(d => d.Fkcourseid)
                .HasConstraintName("FK_testmaster_coursemaster");
        });

        modelBuilder.Entity<Testquestion>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Answer1)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("answer1");
            entity.Property(e => e.Answer2)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("answer2");
            entity.Property(e => e.Answer3)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("answer3");
            entity.Property(e => e.Answer4)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("answer4");
            entity.Property(e => e.Correctanswer).HasColumnName("correctanswer");
            entity.Property(e => e.Explaination)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("explaination");
            entity.Property(e => e.Fktestid).HasColumnName("fktestid");
            entity.Property(e => e.Question)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("question");

            entity.HasOne(d => d.Fktest).WithMany(p => p.Testquestions)
                .HasForeignKey(d => d.Fktestid)
                .HasConstraintName("FK_Testquestions_testmaster");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3214EC07743C6B3F");

            entity.Property(e => e.Password).HasMaxLength(100);
            entity.Property(e => e.Username).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
