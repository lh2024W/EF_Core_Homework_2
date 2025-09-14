using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace EF_Core_Homework_2
{
    public partial class AcademyDBContext : DbContext
    {
        public AcademyDBContext()
        {

        }
        public AcademyDBContext(DbContextOptions<AcademyDBContext> options) : base(options)
        {

        }


        public virtual DbSet<Group> Groups { get; set; }
        public virtual DbSet<Department> Departments { get; set; }

        public virtual DbSet<Faculty> Faculties { get; set; }

        public virtual DbSet<Teacher> Teachers { get; set; }



        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Server=WIN-UKQRC56FDU3;Database=AcademyEFCore;Trusted_Connection=True;TrustServerCertificate=True;");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Group>(entity =>
            {
                entity.HasKey(e => e.GroupId).HasName("PK__GroupsId");
                entity.Property(e => e.GroupId).HasColumnName("groups_id");

                entity.HasIndex(e => e.GroupName, "UQ__GroupsName").IsUnique();
                entity.Property(e => e.GroupName)
                    .HasMaxLength(10)
                    .HasColumnName("groups_name")
                    .IsRequired();

                entity.HasCheckConstraint("CC__GroupRating", "[groups_rating] > 0 AND [groups_rating] <= 5");
                entity.Property(e => e.GroupRating).HasColumnName("groups_rating");

                entity.HasCheckConstraint("CC__GroupYear", "[groups_year] >= 1 AND [groups_year] <= 5");
                entity.Property(e => e.GroupYear).HasColumnName("groups_year");
            });

            
            modelBuilder.Entity<Department>(entity =>
            {
                entity.HasKey(e => e.DepartmentId).HasName("PK__DepartmentId");
                entity.Property(e => e.DepartmentId).HasColumnName("departments_id");

                entity.HasCheckConstraint("CC__DepartmentFinancing", "[departments_financing] > 0");
                entity.Property(e => e.DepartmentFinancing)
                    .HasDefaultValue(0m)
                    .HasColumnType("money")
                    .HasColumnName("departments_financing");
                

                entity.HasIndex(e => e.DepartmentName, "UQ__DepartmeName").IsUnique();
                entity.Property(e => e.DepartmentName)
                    .HasMaxLength(100)
                    .HasColumnName("departments_name")
                    .IsRequired();                              
            });


            modelBuilder.Entity<Faculty>(entity =>
            {
                entity.HasKey(e => e.FacultyId).HasName("PK__FacultieId");
                entity.Property(e => e.FacultyId).HasColumnName("faculties_id");

                entity.HasIndex(e => e.FacultyName, "UQ__FacultieName").IsUnique();
                entity.Property(e => e.FacultyName)
                    .HasMaxLength(100)
                    .HasColumnName("faculties_name")
                    .IsRequired();

            });

            
            
            modelBuilder.Entity<Teacher>(entity =>
            {
                entity.HasKey(e => e.TeacherId).HasName("PK__TeachersId");
                entity.Property(e => e.TeacherId).HasColumnName("teachers_id");

                entity.HasCheckConstraint("CC__TeacherEmploymentDate", "[teachers_employmentDate] > '1990-01-01'");
                entity.Property(e => e.TeacherEmploymentDate)
                    .HasColumnType("date")
                    .HasColumnName("teachers_employmentDate");

                entity.Property(e => e.TeacherName)
                    .HasMaxLength(100)
                    .HasColumnName("teachers_name")
                    .IsRequired();

                entity.HasCheckConstraint("CC__TeacherPremium", "[teachers_premium] > 0");
                entity.Property(e => e.TeacherPremium)
                    .HasColumnType("money")
                    .HasColumnName("teachers_premium")
                    .HasDefaultValue(0m);

                entity.HasCheckConstraint("CC__TeacherSalary", "[teachers_salary] > 0");
                entity.Property(e => e.TeacherSalary)
                    .HasColumnType("money")
                    .HasColumnName("teachers_salary");

                entity.Property(e => e.TeacherSurname)
                    .HasMaxLength(100)
                    .HasColumnName("teachers_surname")
                    .IsRequired();

            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}