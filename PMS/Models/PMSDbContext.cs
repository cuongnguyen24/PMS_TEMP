using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;

#nullable disable

namespace PMS.Models
{
    public partial class PMSDbContext : DbContext
    {
        public PMSDbContext()
        {
        }

        public PMSDbContext(DbContextOptions<PMSDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<TblAdvanceSalary> TblAdvanceSalaries { get; set; }
        public virtual DbSet<TblBaseSalary> TblBaseSalaries { get; set; }
        public virtual DbSet<TblDepartment> TblDepartments { get; set; }
        public virtual DbSet<TblElectricalSafety> TblElectricalSafeties { get; set; }
        public virtual DbSet<TblMenu> TblMenus { get; set; }
        public virtual DbSet<TblMenuRole> TblMenuRoles { get; set; }
        public virtual DbSet<TblNightShift> TblNightShifts { get; set; }
        public virtual DbSet<TblOvertime> TblOvertimes { get; set; }
        public virtual DbSet<TblPhoneInfo> TblPhoneInfos { get; set; }
        public virtual DbSet<TblPhoneLimit> TblPhoneLimits { get; set; }
        public virtual DbSet<TblPosition> TblPositions { get; set; }
        public virtual DbSet<TblRole> TblRoles { get; set; }
        public virtual DbSet<TblTimeKeeping> TblTimeKeepings { get; set; }
        public virtual DbSet<TblUser> TblUsers { get; set; }
        public virtual DbSet<TblUserDepartment> TblUserDepartments { get; set; }
        public virtual DbSet<TblUserPosition> TblUserPositions { get; set; }
        public virtual DbSet<TblUserRole> TblUserRoles { get; set; }
        public virtual DbSet<TblWorkPerformance> TblWorkPerformances { get; set; }
        public virtual DbSet<TblPhuTros> TblPhuTros { get; set; }
        public virtual DbSet<TblLeave> TblLeaves { get; set; }
        public virtual DbSet<TblTimeWork> TblTimeWorks { get; set; }
        public virtual DbSet<TblSalaryChanged> TblSalaryChangeds { get; set; }
        public virtual DbSet<TblMealAllowanceQuota> TblMealAllowanceQuotas { get; set; }
        public virtual DbSet<TblMealAllowance> TblMealAllowances { get; set; }
        public virtual DbSet<TblSalarySettlement> TblSalarySettlements { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Lấy cấu hình từ file appsettings.json
                var configuration = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json")
                    .Build();

                var connectionString = configuration.GetConnectionString("DefaultConnection");
                optionsBuilder.UseSqlServer(connectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {


            modelBuilder.Entity<TblLeave>(entity =>
            {
                entity.ToTable("tblLeave");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                    .HasColumnName("Id")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.UserId)
                    .HasColumnName("UserId")
                    .IsRequired();

                entity.Property(e => e.LeaveDay)
                    .HasColumnName("LeaveDay")
                    .HasColumnType("int");

                entity.Property(e => e.LeaveMonth)
                    .HasColumnName("LeaveMonth")
                    .IsRequired();

                entity.Property(e => e.LeaveYear)
                    .HasColumnName("LeaveYear")
                    .IsRequired();

                entity.Property(e => e.CreatedDate)
                    .HasColumnName("CreatedDate")
                    .HasColumnType("datetime")
                    .IsRequired();

                entity.Property(e => e.CreatedUser)
                    .HasColumnName("CreatedUser")
                    .HasMaxLength(50);

                entity.Property(e => e.ModifiedDate)
                    .HasColumnName("ModifiedDate")
                    .HasColumnType("datetime")
                    .IsRequired();

                entity.Property(e => e.ModifiedUser)
                    .HasColumnName("ModifiedUser")
                    .HasMaxLength(50);

                entity.HasOne(d => d.User)
                    .WithMany(p => p.TblLeaves)
                    .HasForeignKey(d => d.UserId)
                    .HasPrincipalKey(p => p.Id)
                    .OnDelete(DeleteBehavior.NoAction)
                    .HasConstraintName("FK_tblLeave_tblUser");
            });

            modelBuilder.Entity<TblPhuTros>(entity =>
            {
                entity.ToTable("tblPhuTro");

                // Chỉ các trường đang sử dụng
                entity.Property(e => e.PhoneActualUse).HasColumnType("decimal(15, 2)");
                entity.Property(e => e.TaxableIncome).HasColumnType("decimal(15, 2)");
                entity.Property(e => e.IncomeTaxAmount).HasColumnType("decimal(15, 2)");
                entity.Property(e => e.UnionFeeIncome).HasColumnType("decimal(15, 2)");
                entity.Property(e => e.SocialWelfareFund).HasColumnType("decimal(15, 2)");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");
                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.CreatedUser)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.ModifiedUser)
                    .IsRequired()
                    .HasMaxLength(100);
                // Foreign Key
                entity.HasOne(d => d.User)
                    .WithMany(p => p.TblPhuTros)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblPhuTro_User");

                // Unique constraint
                entity.HasIndex(e => new { e.UserId, e.Month, e.Year })
                    .IsUnique()
                    .HasDatabaseName("UK_tblPhuTro_User_Month_Year");
            });


            modelBuilder.Entity<TblAdvanceSalary>(entity =>
            {
                entity.ToTable("tblAdvanceSalary");

                entity.Property(e => e.Id).HasColumnName("Id");

                entity.Property(e => e.UserId).HasColumnName("UserId");

                entity.Property(e => e.Month).HasColumnName("Month");

                entity.Property(e => e.Year).HasColumnName("Year");

                entity.Property(e => e.BackCharge)
                    .HasColumnType("decimal(15, 2)")
                    .HasColumnName("BackCharge");

                entity.Property(e => e.BackPay)
                    .HasColumnType("decimal(15, 2)")
                    .HasColumnName("BackPay");

                entity.Property(e => e.Status).HasColumnName("Status");

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasColumnName("CreatedDate");

                entity.Property(e => e.CreatedUser)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("CreatedUser");

                entity.Property(e => e.ModifiedDate)
                    .HasColumnType("datetime")
                    .HasColumnName("ModifiedDate");

                entity.Property(e => e.ModifiedUser)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("ModifiedUser");

                entity.Property(e => e.AllowanceCoefficient)
                    .HasColumnType("decimal(15, 2)")
                    .HasColumnName("AllowanceCoefficient");

                entity.Property(e => e.TotalCoefficient)
                    .HasColumnType("decimal(15, 2)")
                    .HasColumnName("TotalCoefficient");

                entity.Property(e => e.MonthlyRegimeSalary)
                    .HasColumnType("decimal(15, 2)")
                    .HasColumnName("MonthlyRegimeSalary");

                entity.Property(e => e.AdvanceRegimeSalary)
                    .HasColumnType("decimal(15, 2)")
                    .HasColumnName("AdvanceRegimeSalary");

                entity.Property(e => e.SocialInsurance)
                    .HasColumnType("decimal(15, 2)")
                    .HasColumnName("SocialInsurance");

                entity.Property(e => e.HealthInsurance)
                    .HasColumnType("decimal(15, 2)")
                    .HasColumnName("HealthInsurance");

                entity.Property(e => e.UnemploymentInsurance)
                    .HasColumnType("decimal(15, 2)")
                    .HasColumnName("UnemploymentInsurance");

                entity.Property(e => e.Arrears)
                    .HasColumnType("decimal(15, 2)")
                    .HasColumnName("Arrears");

                entity.Property(e => e.Recovery)
                    .HasColumnType("decimal(15, 2)")
                    .HasColumnName("Recovery");

                entity.Property(e => e.TotalAmount)
                    .HasColumnType("decimal(15, 2)")
                    .HasColumnName("TotalAmount");

                entity.Property(e => e.Notes)
                    .HasMaxLength(500)
                    .HasColumnName("Notes");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.TblAdvanceSalaries)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblAdvanceSalary_User");
            });

            modelBuilder.Entity<TblBaseSalary>(entity =>
            {
                entity.ToTable("tblBaseSalary");

                entity.Property(e => e.DateIssued).HasColumnType("datetime");

                entity.Property(e => e.Description).HasMaxLength(300);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<TblDepartment>(entity =>
            {
                entity.ToTable("tblDepartment");

                entity.Property(e => e.Description).HasMaxLength(300);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(e => e.Note).HasMaxLength(500);

                entity.Property(e => e.ShortName)
                    .IsRequired()
                    .HasMaxLength(50);
                entity.Property(e => e.OrderNumber).HasDefaultValueSql("((-1))");
            });

            modelBuilder.Entity<TblElectricalSafety>(entity =>
            {
                entity.ToTable("tblElectricalSafety");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.CreatedUser)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Kcvi).HasColumnType("decimal(5, 2)");

                entity.Property(e => e.Ki).HasColumnType("decimal(5, 2)");

                entity.Property(e => e.Knqi).HasColumnType("decimal(5, 2)");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedUser)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.TotalDay).HasColumnType("decimal(5, 2)");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.TblElectricalSafeties)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblElectricalSafety_User");
            });

            modelBuilder.Entity<TblMenu>(entity =>
            {
                entity.ToTable("tblMenu");

                entity.Property(e => e.IconUrl).HasMaxLength(150);

                entity.Property(e => e.MetaTitle).HasMaxLength(150);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(e => e.ParentId).HasDefaultValueSql("((-1))");

                entity.Property(e => e.Url)
                    .IsRequired()
                    .HasMaxLength(150);
            });

            modelBuilder.Entity<TblMenuRole>(entity =>
            {
                entity.ToTable("tblMenuRole");

                entity.HasOne(d => d.Menu)
                    .WithMany(p => p.TblMenuRoles)
                    .HasForeignKey(d => d.MenuId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblMenuRole_Menu");

                entity.HasOne(d => d.Role)
                    .WithMany(p => p.TblMenuRoles)
                    .HasForeignKey(d => d.RoleId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblMenuRole_Role");
            });

            modelBuilder.Entity<TblNightShift>(entity =>
            {
                entity.ToTable("tblNightShift");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.CreatedUser)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedUser)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Value).HasColumnType("decimal(5, 2)");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.TblNightShifts)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblNightShift_User");
            });

            modelBuilder.Entity<TblOvertime>(entity =>
            {
                entity.ToTable("tblOvertime");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.CreatedUser)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedUser)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Value).HasColumnType("decimal(5, 2)");

                entity.Property(e => e.Hours).HasColumnType("decimal(5, 2)");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.TblOvertimes)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblOvertime_User");
            });

            modelBuilder.Entity<TblPhoneInfo>(entity =>
            {
                entity.ToTable("tblPhoneInfo");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.CreatedUser)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedUser)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.HasOne(d => d.User)
                    .WithMany(p => p.TblPhoneInfos)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblPhoneInfo_User");
            });

            modelBuilder.Entity<TblPhoneLimit>(entity =>
            {
                entity.ToTable("tblPhoneLimit");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.CreatedUser)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.StartDate).HasColumnType("datetime");

                entity.Property(e => e.EndDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedUser)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Note).HasMaxLength(500);

                entity.HasOne(d => d.Posion)
                    .WithMany(p => p.TblPhoneLimits)
                    .HasForeignKey(d => d.PosionId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblPhoneLimit_Position");
            });

            modelBuilder.Entity<TblPosition>(entity =>
            {
                entity.ToTable("tblPosition");

                entity.Property(e => e.BasicPosiontConfficient).HasColumnType("decimal(5, 2)");

                entity.Property(e => e.DateIssued).HasColumnType("datetime");

                entity.Property(e => e.Description).HasMaxLength(300);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Note).HasMaxLength(500);

                entity.Property(e => e.PosiontConfficient).HasColumnType("decimal(5, 2)");

                entity.Property(e => e.ResponsibilityCoefficient).HasColumnType("decimal(5, 2)");

                entity.Property(e => e.ShortName)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<TblRole>(entity =>
            {
                entity.ToTable("tblRole");

                entity.Property(e => e.Description).HasMaxLength(500);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<TblTimeKeeping>(entity =>
            {
                entity.ToTable("tblTimeKeeping");

                entity.Property(e => e.Cd)
                    .HasColumnType("decimal(5, 2)")
                    .HasColumnName("CD");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.CreatedUser)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.H).HasColumnType("decimal(5, 2)");

                entity.Property(e => e.Kl)
                    .HasColumnType("decimal(5, 2)")
                    .HasColumnName("KL");

                entity.Property(e => e.L).HasColumnType("decimal(5, 2)");

                entity.Property(e => e.Lv)
                    .HasColumnType("decimal(5, 2)")
                    .HasColumnName("LV");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedUser)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Ots)
                    .HasColumnType("decimal(5, 2)")
                    .HasColumnName("OTS");

                entity.Property(e => e.P).HasColumnType("decimal(5, 2)");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.TblTimeKeepings)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblTimeKeeping_User");
            });

            modelBuilder.Entity<TblUser>(entity =>
            {
                entity.ToTable("tblUser");

                entity.Property(e => e.AccountName).HasMaxLength(100);

                entity.Property(e => e.BankNo).HasMaxLength(20);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.CreatedUser)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.DateIssued).HasColumnType("datetime");

                entity.Property(e => e.Description).HasMaxLength(300);

                entity.Property(e => e.Dob).HasColumnType("datetime");

                entity.Property(e => e.EmailAddress)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.EmploymentDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedUser)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Password).HasMaxLength(50);

                entity.Property(e => e.SalaryConfficient).HasColumnType("decimal(6, 3)");

                entity.Property(e => e.UserCode)
                    .IsRequired()
                    .HasMaxLength(30);
            });

            modelBuilder.Entity<TblUserDepartment>(entity =>
            {
                entity.ToTable("tblUserDepartment");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.CreatedUser)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.DateIssued).HasColumnType("datetime");

                entity.Property(e => e.StartDate).HasColumnType("datetime");

                entity.Property(e => e.EndDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedUser)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.OrderNumber).HasDefaultValueSql("((-1))");

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.TblUserDepartments)
                    .HasForeignKey(d => d.DepartmentId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblUserDepartment_Department");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.TblUserDepartments)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblUserDepartment_User");
            });

            modelBuilder.Entity<TblUserPosition>(entity =>
            {
                entity.ToTable("tblUserPosition");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.CreatedUser)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.DateIssued).HasColumnType("datetime");

                entity.Property(e => e.StartDate).HasColumnType("datetime");

                entity.Property(e => e.EndDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedUser)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.OrderNumber).HasDefaultValueSql("((-1))");

                entity.HasOne(d => d.Position)
                    .WithMany(p => p.TblUserPositions)
                    .HasForeignKey(d => d.PositionId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblUserPosition_Position");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.TblUserPositions)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblUserPosition_User");
            });

            modelBuilder.Entity<TblUserRole>(entity =>
            {
                entity.ToTable("tblUserRole");

                entity.HasOne(d => d.Role)
                    .WithMany(p => p.TblUserRoles)
                    .HasForeignKey(d => d.RoleId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblUserRole_Role");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.TblUserRoles)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblUserRole_User");
            });

            modelBuilder.Entity<TblWorkPerformance>(entity =>
            {
                entity.ToTable("tblWorkPerformance");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.CreatedUser)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Kdhi).HasColumnType("decimal(5, 2)");

                entity.Property(e => e.Kncdi).HasColumnType("decimal(5, 2)");

                entity.Property(e => e.Kti).HasColumnType("decimal(5, 2)");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedUser)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Ndhi).HasColumnType("decimal(5, 2)");

                entity.Property(e => e.Nncdi).HasColumnType("decimal(5, 2)");

                entity.Property(e => e.Note).HasMaxLength(500);

                entity.Property(e => e.Nti).HasColumnType("decimal(5, 2)");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.TblWorkPerformances)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblWorkPerformance_User");
            });

            modelBuilder.Entity<TblTimeWork>(entity =>
            {
                entity.ToTable("tblTimeWork");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.CreatedUser)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedUser)
                    .IsRequired()
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<TblSalaryChanged>(entity =>
            {
                entity.ToTable("tblSalaryChanged");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.CreatedUser)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedUser)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.SalaryCalculate)
                    .HasColumnType("decimal(6, 3)")
                    .HasColumnName("Salary_Calculate");

                entity.Property(e => e.SalaryCurrent)
                    .HasColumnType("decimal(6, 3)")
                    .HasColumnName("Salary_Current");

                entity.Property(e => e.TotalConfficientCalculator)
                    .HasColumnType("decimal(6, 3)")
                    .HasColumnName("TotalConfficient_Calculator");

                entity.Property(e => e.TotalConfficientCurrent)
                    .HasColumnType("decimal(6, 3)")
                    .HasColumnName("TotalConfficient_Current");
            });

            modelBuilder.Entity<TblMealAllowanceQuota>(entity =>
            {
                entity.ToTable("TblMealAllowanceQuota");

                entity.Property(e => e.Id).HasColumnName("Id");

                entity.Property(e => e.TypeName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("TypeName");

                entity.Property(e => e.TypeValue)
                    .IsRequired()
                    .HasColumnType("int")
                    .HasColumnName("TypeValue");

                entity.Property(e => e.OrderNumber).HasColumnName("OrderNumber");

                entity.Property(e => e.Description)
                    .HasMaxLength(500)
                    .HasColumnName("Description");

                entity.Property(e => e.StartDate)
                    .HasColumnType("date")
                    .HasColumnName("StartDate");

                entity.Property(e => e.EndDate)
                    .HasColumnType("date")
                    .HasColumnName("EndDate");

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime2")
                    .HasColumnName("CreatedDate");

                entity.Property(e => e.CreatedUser)
                    .HasMaxLength(50)
                    .HasColumnName("CreatedUser");

                entity.Property(e => e.ModifiedDate)
                    .HasColumnType("datetime2")
                    .HasColumnName("ModifiedDate");

                entity.Property(e => e.ModifiedUser)
                    .HasMaxLength(50)
                    .HasColumnName("ModifiedUser");

                entity.Property(e => e.Status).HasColumnName("Status");

                // Tạo index cho TypeName để tìm kiếm nhanh
                entity.HasIndex(e => e.TypeName)
                    .HasDatabaseName("IX_TblMealAllowanceQuota_TypeName");
                
                // Tạo index cho OrderNumber để sắp xếp
                entity.HasIndex(e => e.OrderNumber)
                    .HasDatabaseName("IX_TblMealAllowanceQuota_OrderNumber");
            });

            modelBuilder.Entity<TblMealAllowance>(entity =>
            {
                entity.ToTable("TblMealAllowance");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                    .HasColumnName("Id")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.UserId)
                    .HasColumnName("UserId")
                    .IsRequired();

                entity.Property(e => e.Month)
                    .HasColumnName("Month")
                    .IsRequired();

                entity.Property(e => e.Year)
                    .HasColumnName("Year")
                    .IsRequired();

                entity.Property(e => e.Type1WorkDays)
                    .HasColumnName("Type1WorkDays")
                    .HasColumnType("decimal(10, 2)");

                entity.Property(e => e.Type2WorkDays)
                    .HasColumnName("Type2WorkDays")
                    .HasColumnType("decimal(10, 2)");

                entity.Property(e => e.Type3WorkDays)
                    .HasColumnName("Type3WorkDays")
                    .HasColumnType("decimal(10, 2)");

                entity.Property(e => e.Type4WorkDays)
                    .HasColumnName("Type4WorkDays")
                    .HasColumnType("decimal(10, 2)");

                entity.Property(e => e.MealAllowance)
                    .HasColumnName("MealAllowance")
                    .HasColumnType("decimal(10, 2)");

                entity.Property(e => e.NightShiftPay)
                    .HasColumnName("NightShiftPay")
                    .HasColumnType("decimal(10, 2)");

                entity.Property(e => e.OvertimePay)
                    .HasColumnName("OvertimePay")
                    .HasColumnType("decimal(10, 2)");

                entity.Property(e => e.TotalAmount)
                    .HasColumnName("TotalAmount")
                    .HasColumnType("decimal(10, 2)");

                entity.Property(e => e.Notes)
                    .HasColumnName("Notes")
                    .HasMaxLength(500);

                entity.Property(e => e.Status)
                    .HasColumnName("Status")
                    .IsRequired();

                entity.Property(e => e.CreatedDate)
                    .HasColumnName("CreatedDate")
                    .HasColumnType("datetime")
                    .IsRequired();

                entity.Property(e => e.CreatedUser)
                    .HasColumnName("CreatedUser")
                    .HasMaxLength(100);

                entity.Property(e => e.ModifiedDate)
                    .HasColumnName("ModifiedDate")
                    .HasColumnType("datetime")
                    .IsRequired();

                entity.Property(e => e.ModifiedUser)
                    .HasColumnName("ModifiedUser")
                    .HasMaxLength(100);

                // Foreign key relationship
                entity.HasOne(d => d.User)
                    .WithMany()
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_TblMealAllowance_User");

                // Tạo index cho UserId, Month, Year để tìm kiếm nhanh
                entity.HasIndex(e => new { e.UserId, e.Month, e.Year })
                    .HasDatabaseName("IX_TblMealAllowance_User_Month_Year");
            });

            // Cấu hình cho TblSalarySettlement
            modelBuilder.Entity<TblSalarySettlement>(entity =>
            {
                entity.ToTable("TblSalarySettlement");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                    .HasColumnName("Id")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.UserId)
                    .HasColumnName("UserId")
                    .IsRequired();

                entity.Property(e => e.Month)
                    .HasColumnName("Month")
                    .IsRequired();

                entity.Property(e => e.Year)
                    .HasColumnName("Year")
                    .IsRequired();

                entity.Property(e => e.AdvancePayment)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("AdvancePayment");

                entity.Property(e => e.RegimeSalarySettlement)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("RegimeSalarySettlement");

                entity.Property(e => e.MealAllowance)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("MealAllowance");

                entity.Property(e => e.NightShiftOvertime)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("NightShiftOvertime");

                entity.Property(e => e.RetroactivePayment)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("RetroactivePayment");

                entity.Property(e => e.RetroactiveCollection)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("RetroactiveCollection");

                entity.Property(e => e.Notes)
                    .HasMaxLength(500)
                    .HasColumnName("Notes");

                entity.Property(e => e.Status)
                    .HasColumnName("Status")
                    .IsRequired();

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime2")
                    .HasColumnName("CreatedDate");

                entity.Property(e => e.CreatedUser)
                    .HasMaxLength(50)
                    .HasColumnName("CreatedUser");

                entity.Property(e => e.ModifiedDate)
                    .HasColumnType("datetime2")
                    .HasColumnName("ModifiedDate");

                entity.Property(e => e.ModifiedUser)
                    .HasMaxLength(50)
                    .HasColumnName("ModifiedUser");

                // Foreign key relationship với TblUser
                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_TblSalarySettlement_User");

                // Tạo unique index cho UserId, Month, Year để tránh duplicate
                entity.HasIndex(e => new { e.UserId, e.Month, e.Year })
                    .IsUnique()
                    .HasDatabaseName("IX_TblSalarySettlement_User_Month_Year_Unique");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
