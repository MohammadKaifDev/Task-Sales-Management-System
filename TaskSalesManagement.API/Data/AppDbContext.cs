// Data/AppDbContext.cs
// UPDATED in Phase 4: Changed base class from DbContext
// to IdentityDbContext<ApplicationUser>.
// This tells EF Core to also create all Identity tables:
// AspNetUsers, AspNetRoles, AspNetUserRoles,
// AspNetUserClaims, AspNetUserLogins, AspNetUserTokens

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TaskSalesManagement.API.Models;

namespace TaskSalesManagement.API.Data
{
    // ✅ KEY CHANGE: Was DbContext, now IdentityDbContext<ApplicationUser>
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // ─────────────────────────────────────────────
        // OUR BUSINESS TABLES
        // ─────────────────────────────────────────────
        public DbSet<TaskItem> Tasks { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Sale> Sales { get; set; }

        // Identity tables are added automatically by IdentityDbContext:
        // AspNetUsers, AspNetRoles, AspNetUserRoles,
        // AspNetUserClaims, AspNetUserLogins, AspNetUserTokens

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // MUST call base first - sets up all Identity table configurations
            base.OnModelCreating(modelBuilder);

            // ── APPLICATIONUSER CONFIGURATION ─────────────────
            modelBuilder.Entity<ApplicationUser>(entity =>
            {
                // Link ApplicationUser → Employee (optional FK)
                entity.HasOne(u => u.Employee)
                      .WithOne()
                      .HasForeignKey<ApplicationUser>(u => u.EmployeeId)
                      .OnDelete(DeleteBehavior.SetNull)
                      .IsRequired(false);
            });

            // ── EMPLOYEE TABLE ─────────────────────────────────
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.ToTable("Employees");

                entity.HasIndex(e => e.Email)
                      .IsUnique()
                      .HasDatabaseName("IX_Employees_Email");

                entity.Property(e => e.IsActive)
                      .HasDefaultValue(true);

                entity.Property(e => e.Role)
                      .HasDefaultValue("User");

                entity.Property(e => e.CreatedDate)
                      .HasDefaultValueSql("GETUTCDATE()");
            });

            // ── TASK TABLE ─────────────────────────────────────
            modelBuilder.Entity<TaskItem>(entity =>
            {
                entity.ToTable("Tasks");

                entity.Property(e => e.Status)
                      .HasDefaultValue("Pending");

                entity.Property(e => e.Priority)
                      .HasDefaultValue("Medium");

                entity.Property(e => e.CreatedDate)
                      .HasDefaultValueSql("GETUTCDATE()");

                entity.HasOne(t => t.Employee)
                      .WithMany(e => e.Tasks)
                      .HasForeignKey(t => t.AssignedEmployeeId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // ── SALE TABLE ─────────────────────────────────────
            modelBuilder.Entity<Sale>(entity =>
            {
                entity.ToTable("Sales");

                entity.Property(e => e.Status)
                      .HasDefaultValue("Pending");

                entity.Property(e => e.DiscountPercent)
                      .HasDefaultValue(0);

                entity.Property(e => e.CreatedDate)
                      .HasDefaultValueSql("GETUTCDATE()");

                entity.HasIndex(e => e.SaleDate)
                      .HasDatabaseName("IX_Sales_SaleDate");

                entity.HasIndex(e => e.EmployeeId)
                      .HasDatabaseName("IX_Sales_EmployeeId");

                entity.HasOne(s => s.Employee)
      .WithMany(e => e.Sales)
      .HasForeignKey(s => s.EmployeeId)
      .OnDelete(DeleteBehavior.Restrict);
            });

            // ── SEED: IDENTITY ROLES ───────────────────────────
            // Pre-create the Admin and User roles in AspNetRoles table
            modelBuilder.Entity<IdentityRole>().HasData(
                new IdentityRole
                {
                    Id = "role-admin-guid-001",
                    Name = "Admin",
                    NormalizedName = "ADMIN",
                    ConcurrencyStamp = "role-admin-stamp-001"
                },
                new IdentityRole
                {
                    Id = "role-user-guid-002",
                    Name = "User",
                    NormalizedName = "USER",
                    ConcurrencyStamp = "role-user-stamp-002"
                }
            );

            // ── SEED: DEFAULT ADMIN USER ───────────────────────
            // Creates a default admin account for first login
            // Password: Admin@123456 (change immediately in production)
            var hasher = new PasswordHasher<ApplicationUser>();

            var adminUser = new ApplicationUser
            {
                Id = "user-admin-guid-001",
                UserName = "admin@tasksales.com",
                NormalizedUserName = "ADMIN@TASKSALES.COM",
                Email = "admin@tasksales.com",
                NormalizedEmail = "ADMIN@TASKSALES.COM",
                FullName = "System Administrator",
                Role = "Admin",
                IsActive = true,
                EmailConfirmed = true,
                CreatedDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                ConcurrencyStamp = "admin-concurrency-stamp",
                SecurityStamp = "admin-security-stamp-001"
            };

            adminUser.PasswordHash = hasher.HashPassword(adminUser, "Admin@123456");

            var regularUser = new ApplicationUser
            {
                Id = "user-regular-guid-002",
                UserName = "user@tasksales.com",
                NormalizedUserName = "USER@TASKSALES.COM",
                Email = "user@tasksales.com",
                NormalizedEmail = "USER@TASKSALES.COM",
                FullName = "Regular User",
                Role = "User",
                EmployeeId = 2,  // Linked to Bob Martinez
                IsActive = true,
                EmailConfirmed = true,
                CreatedDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                ConcurrencyStamp = "user-concurrency-stamp",
                SecurityStamp = "user-security-stamp-002"
            };

            regularUser.PasswordHash = hasher.HashPassword(regularUser, "User@123456");

            modelBuilder.Entity<ApplicationUser>().HasData(adminUser, regularUser);

            // Assign roles to seeded users in AspNetUserRoles table
            modelBuilder.Entity<IdentityUserRole<string>>().HasData(
                new IdentityUserRole<string>
                {
                    UserId = "user-admin-guid-001",
                    RoleId = "role-admin-guid-001"
                },
                new IdentityUserRole<string>
                {
                    UserId = "user-regular-guid-002",
                    RoleId = "role-user-guid-002"
                }
            );

            // ── SEED: EMPLOYEES ────────────────────────────────
            modelBuilder.Entity<Employee>().HasData(
                new Employee
                {
                    EmployeeId = 1,
                    Name = "Alice Johnson",
                    Email = "alice.johnson@company.com",
                    Phone = "555-0101",
                    Department = "IT",
                    JobTitle = "Senior Developer",
                    Role = "Admin",
                    Salary = 85000.00m,
                    IsActive = true,
                    JoiningDate = new DateTime(2022, 1, 15, 0, 0, 0, DateTimeKind.Utc),
                    CreatedDate = new DateTime(2022, 1, 15, 0, 0, 0, DateTimeKind.Utc)
                },
                new Employee
                {
                    EmployeeId = 2,
                    Name = "Bob Martinez",
                    Email = "bob.martinez@company.com",
                    Phone = "555-0102",
                    Department = "Sales",
                    JobTitle = "Sales Executive",
                    Role = "User",
                    Salary = 55000.00m,
                    IsActive = true,
                    JoiningDate = new DateTime(2022, 6, 1, 0, 0, 0, DateTimeKind.Utc),
                    CreatedDate = new DateTime(2022, 6, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Employee
                {
                    EmployeeId = 3,
                    Name = "Carol White",
                    Email = "carol.white@company.com",
                    Phone = "555-0103",
                    Department = "HR",
                    JobTitle = "HR Manager",
                    Role = "User",
                    Salary = 62000.00m,
                    IsActive = true,
                    JoiningDate = new DateTime(2021, 9, 10, 0, 0, 0, DateTimeKind.Utc),
                    CreatedDate = new DateTime(2021, 9, 10, 0, 0, 0, DateTimeKind.Utc)
                },
                new Employee
                {
                    EmployeeId = 4,
                    Name = "David Lee",
                    Email = "david.lee@company.com",
                    Phone = "555-0104",
                    Department = "Sales",
                    JobTitle = "Sales Manager",
                    Role = "Admin",
                    Salary = 72000.00m,
                    IsActive = true,
                    JoiningDate = new DateTime(2020, 3, 20, 0, 0, 0, DateTimeKind.Utc),
                    CreatedDate = new DateTime(2020, 3, 20, 0, 0, 0, DateTimeKind.Utc)
                }
            );

            // ── SEED: TASKS ────────────────────────────────────
            modelBuilder.Entity<TaskItem>().HasData(
                new TaskItem
                {
                    TaskId = 1,
                    Title = "Setup Project Structure",
                    Description = "Initialize the ASP.NET Core API project",
                    AssignedEmployeeId = 1,
                    Priority = "High",
                    Status = "Completed",
                    CreatedDate = new DateTime(2024, 1, 10, 0, 0, 0, DateTimeKind.Utc),
                    DueDate = new DateTime(2024, 1, 15, 0, 0, 0, DateTimeKind.Utc)
                },
                new TaskItem
                {
                    TaskId = 2,
                    Title = "Design Database Schema",
                    Description = "Create SQL Server tables for all modules",
                    AssignedEmployeeId = 1,
                    Priority = "High",
                    Status = "In Progress",
                    CreatedDate = new DateTime(2024, 1, 12, 0, 0, 0, DateTimeKind.Utc),
                    DueDate = new DateTime(2024, 1, 20, 0, 0, 0, DateTimeKind.Utc)
                },
                new TaskItem
                {
                    TaskId = 3,
                    Title = "Build Sales CRUD API",
                    Description = "Create REST endpoints for Sales management",
                    AssignedEmployeeId = 2,
                    Priority = "Medium",
                    Status = "Pending",
                    CreatedDate = new DateTime(2024, 1, 15, 0, 0, 0, DateTimeKind.Utc),
                    DueDate = new DateTime(2024, 2, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new TaskItem
                {
                    TaskId = 4,
                    Title = "Onboard New Sales Reps",
                    Description = "Conduct orientation for new sales team members",
                    AssignedEmployeeId = 3,
                    Priority = "Medium",
                    Status = "Pending",
                    CreatedDate = new DateTime(2024, 1, 16, 0, 0, 0, DateTimeKind.Utc),
                    DueDate = new DateTime(2024, 2, 5, 0, 0, 0, DateTimeKind.Utc)
                },
                new TaskItem
                {
                    TaskId = 5,
                    Title = "Q1 Sales Target Review",
                    Description = "Review and set Q1 sales targets for the team",
                    AssignedEmployeeId = 4,
                    Priority = "High",
                    Status = "Pending",
                    CreatedDate = new DateTime(2024, 1, 18, 0, 0, 0, DateTimeKind.Utc),
                    DueDate = new DateTime(2024, 2, 10, 0, 0, 0, DateTimeKind.Utc)
                }
            );

            // ── SEED: SALES ────────────────────────────────────
            modelBuilder.Entity<Sale>().HasData(
                new Sale
                {
                    SaleId = 1,
                    ProductName = "Laptop Pro 15",
                    Category = "Electronics",
                    ProductCode = "LAP-001",
                    Quantity = 2,
                    UnitPrice = 1299.99m,
                    DiscountPercent = 5,
                    TotalAmount = 2469.98m,
                    Status = "Delivered",
                    SaleChannel = "Online",
                    CustomerName = "TechCorp Ltd",
                    Region = "North",
                    EmployeeId = 2,
                    SaleDate = new DateTime(2024, 1, 5, 0, 0, 0, DateTimeKind.Utc),
                    CreatedDate = new DateTime(2024, 1, 5, 0, 0, 0, DateTimeKind.Utc)
                },
                new Sale
                {
                    SaleId = 2,
                    ProductName = "Wireless Mouse",
                    Category = "Accessories",
                    ProductCode = "ACC-005",
                    Quantity = 10,
                    UnitPrice = 49.99m,
                    DiscountPercent = 10,
                    TotalAmount = 449.91m,
                    Status = "Delivered",
                    SaleChannel = "In-Store",
                    CustomerName = "Office Solutions Inc",
                    Region = "South",
                    EmployeeId = 2,
                    SaleDate = new DateTime(2024, 2, 12, 0, 0, 0, DateTimeKind.Utc),
                    CreatedDate = new DateTime(2024, 2, 12, 0, 0, 0, DateTimeKind.Utc)
                },
                new Sale
                {
                    SaleId = 3,
                    ProductName = "Project Management Software",
                    Category = "Software",
                    ProductCode = "SW-101",
                    Quantity = 5,
                    UnitPrice = 299.00m,
                    DiscountPercent = 0,
                    TotalAmount = 1495.00m,
                    Status = "Confirmed",
                    SaleChannel = "Phone",
                    CustomerName = "StartupXYZ",
                    Region = "East",
                    EmployeeId = 4,
                    SaleDate = new DateTime(2024, 3, 8, 0, 0, 0, DateTimeKind.Utc),
                    CreatedDate = new DateTime(2024, 3, 8, 0, 0, 0, DateTimeKind.Utc)
                },
                new Sale
                {
                    SaleId = 4,
                    ProductName = "4K Monitor 27\"",
                    Category = "Electronics",
                    ProductCode = "MON-027",
                    Quantity = 3,
                    UnitPrice = 599.99m,
                    DiscountPercent = 8,
                    TotalAmount = 1655.97m,
                    Status = "Shipped",
                    SaleChannel = "Online",
                    CustomerName = "Creative Agency",
                    Region = "West",
                    EmployeeId = 2,
                    SaleDate = new DateTime(2024, 4, 20, 0, 0, 0, DateTimeKind.Utc),
                    CreatedDate = new DateTime(2024, 4, 20, 0, 0, 0, DateTimeKind.Utc)
                },
                new Sale
                {
                    SaleId = 5,
                    ProductName = "Ergonomic Office Chair",
                    Category = "Furniture",
                    ProductCode = "FUR-012",
                    Quantity = 6,
                    UnitPrice = 349.00m,
                    DiscountPercent = 15,
                    TotalAmount = 1779.90m,
                    Status = "Delivered",
                    SaleChannel = "In-Store",
                    CustomerName = "FinanceGroup Ltd",
                    Region = "North",
                    EmployeeId = 4,
                    SaleDate = new DateTime(2024, 5, 3, 0, 0, 0, DateTimeKind.Utc),
                    CreatedDate = new DateTime(2024, 5, 3, 0, 0, 0, DateTimeKind.Utc)
                },
                new Sale
                {
                    SaleId = 6,
                    ProductName = "Cloud Storage Plan Annual",
                    Category = "Software",
                    ProductCode = "SW-202",
                    Quantity = 20,
                    UnitPrice = 99.00m,
                    DiscountPercent = 20,
                    TotalAmount = 1584.00m,
                    Status = "Delivered",
                    SaleChannel = "Online",
                    CustomerName = "MediaHouse Co",
                    Region = "East",
                    EmployeeId = 2,
                    SaleDate = new DateTime(2024, 6, 18, 0, 0, 0, DateTimeKind.Utc),
                    CreatedDate = new DateTime(2024, 6, 18, 0, 0, 0, DateTimeKind.Utc)
                },
                new Sale
                {
                    SaleId = 7,
                    ProductName = "USB-C Hub 7-Port",
                    Category = "Accessories",
                    ProductCode = "ACC-021",
                    Quantity = 15,
                    UnitPrice = 79.99m,
                    DiscountPercent = 0,
                    TotalAmount = 1199.85m,
                    Status = "Pending",
                    SaleChannel = "Online",
                    CustomerName = "Remote Team Inc",
                    Region = "West",
                    EmployeeId = 4,
                    SaleDate = new DateTime(2024, 7, 25, 0, 0, 0, DateTimeKind.Utc),
                    CreatedDate = new DateTime(2024, 7, 25, 0, 0, 0, DateTimeKind.Utc)
                },
                new Sale
                {
                    SaleId = 8,
                    ProductName = "Laptop Pro 15",
                    Category = "Electronics",
                    ProductCode = "LAP-001",
                    Quantity = 1,
                    UnitPrice = 1299.99m,
                    DiscountPercent = 0,
                    TotalAmount = 1299.99m,
                    Status = "Cancelled",
                    SaleChannel = "Phone",
                    CustomerName = "IndependentUser",
                    Region = "South",
                    EmployeeId = 2,
                    SaleDate = new DateTime(2024, 8, 10, 0, 0, 0, DateTimeKind.Utc),
                    CreatedDate = new DateTime(2024, 8, 10, 0, 0, 0, DateTimeKind.Utc)
                },
                new Sale
                {
                    SaleId = 9,
                    ProductName = "Standing Desk Electric",
                    Category = "Furniture",
                    ProductCode = "FUR-030",
                    Quantity = 4,
                    UnitPrice = 799.00m,
                    DiscountPercent = 10,
                    TotalAmount = 2876.40m,
                    Status = "Delivered",
                    SaleChannel = "Partner",
                    CustomerName = "Enterprise Co",
                    Region = "North",
                    EmployeeId = 4,
                    SaleDate = new DateTime(2024, 9, 14, 0, 0, 0, DateTimeKind.Utc),
                    CreatedDate = new DateTime(2024, 9, 14, 0, 0, 0, DateTimeKind.Utc)
                },
                new Sale
                {
                    SaleId = 10,
                    ProductName = "Noise Cancelling Headset",
                    Category = "Accessories",
                    ProductCode = "ACC-033",
                    Quantity = 8,
                    UnitPrice = 199.99m,
                    DiscountPercent = 5,
                    TotalAmount = 1519.92m,
                    Status = "Confirmed",
                    SaleChannel = "Online",
                    CustomerName = "CallCenter Ltd",
                    Region = "East",
                    EmployeeId = 2,
                    SaleDate = new DateTime(2024, 10, 22, 0, 0, 0, DateTimeKind.Utc),
                    CreatedDate = new DateTime(2024, 10, 22, 0, 0, 0, DateTimeKind.Utc)
                }
            );
        }
    }
}