using System;
using System.Collections.Generic;
using BestApp.Models;
using Microsoft.EntityFrameworkCore;

namespace BestApp.Data;

public partial class RemontNewContext : DbContext
{
    public RemontNewContext()
    {
    }

    public RemontNewContext(DbContextOptions<RemontNewContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Comment> Comments { get; set; }

    public virtual DbSet<Request> Requests { get; set; }

    public virtual DbSet<RequestStatus> RequestStatuses { get; set; }

    public virtual DbSet<Tech> Teches { get; set; }

    public virtual DbSet<TechType> TechTypes { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserType> UserTypes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=RemontNEW;Trusted_Connection=true;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Comment>(entity =>
        {
            entity.Property(e => e.CommentId).HasColumnName("commentID");
            entity.Property(e => e.MasterId).HasColumnName("masterID");
            entity.Property(e => e.Message)
                .HasMaxLength(255)
                .HasColumnName("message");
            entity.Property(e => e.RequestId).HasColumnName("requestID");

          
        });

        modelBuilder.Entity<Request>(entity =>
        {
            entity.Property(e => e.RequestId).HasColumnName("requestID");
            entity.Property(e => e.ClientId).HasColumnName("clientID");
            entity.Property(e => e.CompletionDate)
                .HasMaxLength(255)
                .HasColumnName("completionDate");
            entity.Property(e => e.MasterId).HasColumnName("masterID");
            entity.Property(e => e.ProblemDescryption)
                .HasMaxLength(255)
                .HasColumnName("problemDescryption");
            entity.Property(e => e.RequestStatusId).HasColumnName("requestStatusID");
            entity.Property(e => e.StartDate)
                .HasMaxLength(255)
                .HasColumnName("startDate");
            entity.Property(e => e.TechId).HasColumnName("TechID");

          
        });

        modelBuilder.Entity<RequestStatus>(entity =>
        {
            entity.ToTable("RequestStatus");

            entity.Property(e => e.RequestStatusId).HasColumnName("requestStatusID");
            entity.Property(e => e.RequestStatus1)
                .HasMaxLength(255)
                .HasColumnName("requestStatus");
        });

        modelBuilder.Entity<Tech>(entity =>
        {
            entity.ToTable("Tech");

            entity.Property(e => e.TechId).HasColumnName("TechID");
            entity.Property(e => e.ClimateTechModel)
                .HasMaxLength(255)
                .HasColumnName("climateTechModel");
            entity.Property(e => e.TechTypeId).HasColumnName("TechTypeID");

          
        });

        modelBuilder.Entity<TechType>(entity =>
        {
            entity.ToTable("TechType");

            entity.Property(e => e.TechTypeId).HasColumnName("TechTypeID");
            entity.Property(e => e.ClimateTechType)
                .HasMaxLength(255)
                .HasColumnName("climateTechType");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("User");

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.Login).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.Password).HasMaxLength(255);
            entity.Property(e => e.Patronymic).HasMaxLength(255);
            entity.Property(e => e.Surname).HasMaxLength(255);
            entity.Property(e => e.UserTypeId).HasColumnName("UserTypeID");

          
        });

        modelBuilder.Entity<UserType>(entity =>
        {
            entity.ToTable("UserType");

            entity.Property(e => e.UserTypeId).HasColumnName("UserTypeID");
            entity.Property(e => e.Type).HasMaxLength(255);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
