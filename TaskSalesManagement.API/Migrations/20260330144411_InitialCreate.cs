using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TaskSalesManagement.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    EmployeeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Department = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    JobTitle = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "User"),
                    JoiningDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TerminationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Salary = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.EmployeeId);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: true),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RefreshToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefreshTokenExpiry = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastLoginDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Sales",
                columns: table => new
                {
                    SaleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ProductCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DiscountPercent = table.Column<decimal>(type: "decimal(5,2)", nullable: false, defaultValue: 0m),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "Pending"),
                    SaleChannel = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CustomerName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CustomerEmail = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Region = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    SaleDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EmployeeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sales", x => x.SaleId);
                    table.ForeignKey(
                        name: "FK_Sales_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Tasks",
                columns: table => new
                {
                    TaskId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    AssignedEmployeeId = table.Column<int>(type: "int", nullable: true),
                    Priority = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "Medium"),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "Pending"),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EstimatedHours = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ActualHours = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tasks", x => x.TaskId);
                    table.ForeignKey(
                        name: "FK_Tasks_Employees_AssignedEmployeeId",
                        column: x => x.AssignedEmployeeId,
                        principalTable: "Employees",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "role-admin-guid-001", "role-admin-stamp-001", "Admin", "ADMIN" },
                    { "role-user-guid-002", "role-user-stamp-002", "User", "USER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "CreatedDate", "Email", "EmailConfirmed", "EmployeeId", "FullName", "IsActive", "LastLoginDate", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RefreshToken", "RefreshTokenExpiry", "Role", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "user-admin-guid-001", 0, "admin-concurrency-stamp", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "admin@tasksales.com", true, null, "System Administrator", true, null, false, null, "ADMIN@TASKSALES.COM", "ADMIN@TASKSALES.COM", "AQAAAAIAAYagAAAAEGAuwqurbvzAZ2VEV41xGKBqmfqK+UoV/WL2yXOOekpv/ZFTgIiZuWB63dIn9whnJw==", null, false, null, null, "Admin", "admin-security-stamp-001", false, "admin@tasksales.com" });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "EmployeeId", "CreatedDate", "Department", "Email", "IsActive", "JobTitle", "JoiningDate", "LastModifiedDate", "Name", "Phone", "Role", "Salary", "TerminationDate" },
                values: new object[,]
                {
                    { 1, new DateTime(2022, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), "IT", "alice.johnson@company.com", true, "Senior Developer", new DateTime(2022, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), null, "Alice Johnson", "555-0101", "Admin", 85000.00m, null },
                    { 2, new DateTime(2022, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Sales", "bob.martinez@company.com", true, "Sales Executive", new DateTime(2022, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Bob Martinez", "555-0102", "User", 55000.00m, null },
                    { 3, new DateTime(2021, 9, 10, 0, 0, 0, 0, DateTimeKind.Utc), "HR", "carol.white@company.com", true, "HR Manager", new DateTime(2021, 9, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, "Carol White", "555-0103", "User", 62000.00m, null },
                    { 4, new DateTime(2020, 3, 20, 0, 0, 0, 0, DateTimeKind.Utc), "Sales", "david.lee@company.com", true, "Sales Manager", new DateTime(2020, 3, 20, 0, 0, 0, 0, DateTimeKind.Utc), null, "David Lee", "555-0104", "Admin", 72000.00m, null }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "role-admin-guid-001", "user-admin-guid-001" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "CreatedDate", "Email", "EmailConfirmed", "EmployeeId", "FullName", "IsActive", "LastLoginDate", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RefreshToken", "RefreshTokenExpiry", "Role", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "user-regular-guid-002", 0, "user-concurrency-stamp", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "user@tasksales.com", true, 2, "Regular User", true, null, false, null, "USER@TASKSALES.COM", "USER@TASKSALES.COM", "AQAAAAIAAYagAAAAELuthN0G4/hxKY9Lq+/OMVeaMupG3/ynrGZcR4u9hc6jMbhvwOuU+EjnPGqhvDE8WA==", null, false, null, null, "User", "user-security-stamp-002", false, "user@tasksales.com" });

            migrationBuilder.InsertData(
                table: "Sales",
                columns: new[] { "SaleId", "Category", "CreatedDate", "CustomerEmail", "CustomerName", "DiscountPercent", "EmployeeId", "LastModifiedDate", "Notes", "ProductCode", "ProductName", "Quantity", "Region", "SaleChannel", "SaleDate", "Status", "TotalAmount", "UnitPrice" },
                values: new object[,]
                {
                    { 1, "Electronics", new DateTime(2024, 1, 5, 0, 0, 0, 0, DateTimeKind.Utc), null, "TechCorp Ltd", 5m, 2, null, null, "LAP-001", "Laptop Pro 15", 2, "North", "Online", new DateTime(2024, 1, 5, 0, 0, 0, 0, DateTimeKind.Utc), "Delivered", 2469.98m, 1299.99m },
                    { 2, "Accessories", new DateTime(2024, 2, 12, 0, 0, 0, 0, DateTimeKind.Utc), null, "Office Solutions Inc", 10m, 2, null, null, "ACC-005", "Wireless Mouse", 10, "South", "In-Store", new DateTime(2024, 2, 12, 0, 0, 0, 0, DateTimeKind.Utc), "Delivered", 449.91m, 49.99m }
                });

            migrationBuilder.InsertData(
                table: "Sales",
                columns: new[] { "SaleId", "Category", "CreatedDate", "CustomerEmail", "CustomerName", "EmployeeId", "LastModifiedDate", "Notes", "ProductCode", "ProductName", "Quantity", "Region", "SaleChannel", "SaleDate", "Status", "TotalAmount", "UnitPrice" },
                values: new object[] { 3, "Software", new DateTime(2024, 3, 8, 0, 0, 0, 0, DateTimeKind.Utc), null, "StartupXYZ", 4, null, null, "SW-101", "Project Management Software", 5, "East", "Phone", new DateTime(2024, 3, 8, 0, 0, 0, 0, DateTimeKind.Utc), "Confirmed", 1495.00m, 299.00m });

            migrationBuilder.InsertData(
                table: "Sales",
                columns: new[] { "SaleId", "Category", "CreatedDate", "CustomerEmail", "CustomerName", "DiscountPercent", "EmployeeId", "LastModifiedDate", "Notes", "ProductCode", "ProductName", "Quantity", "Region", "SaleChannel", "SaleDate", "Status", "TotalAmount", "UnitPrice" },
                values: new object[,]
                {
                    { 4, "Electronics", new DateTime(2024, 4, 20, 0, 0, 0, 0, DateTimeKind.Utc), null, "Creative Agency", 8m, 2, null, null, "MON-027", "4K Monitor 27\"", 3, "West", "Online", new DateTime(2024, 4, 20, 0, 0, 0, 0, DateTimeKind.Utc), "Shipped", 1655.97m, 599.99m },
                    { 5, "Furniture", new DateTime(2024, 5, 3, 0, 0, 0, 0, DateTimeKind.Utc), null, "FinanceGroup Ltd", 15m, 4, null, null, "FUR-012", "Ergonomic Office Chair", 6, "North", "In-Store", new DateTime(2024, 5, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Delivered", 1779.90m, 349.00m },
                    { 6, "Software", new DateTime(2024, 6, 18, 0, 0, 0, 0, DateTimeKind.Utc), null, "MediaHouse Co", 20m, 2, null, null, "SW-202", "Cloud Storage Plan Annual", 20, "East", "Online", new DateTime(2024, 6, 18, 0, 0, 0, 0, DateTimeKind.Utc), "Delivered", 1584.00m, 99.00m }
                });

            migrationBuilder.InsertData(
                table: "Sales",
                columns: new[] { "SaleId", "Category", "CreatedDate", "CustomerEmail", "CustomerName", "EmployeeId", "LastModifiedDate", "Notes", "ProductCode", "ProductName", "Quantity", "Region", "SaleChannel", "SaleDate", "Status", "TotalAmount", "UnitPrice" },
                values: new object[,]
                {
                    { 7, "Accessories", new DateTime(2024, 7, 25, 0, 0, 0, 0, DateTimeKind.Utc), null, "Remote Team Inc", 4, null, null, "ACC-021", "USB-C Hub 7-Port", 15, "West", "Online", new DateTime(2024, 7, 25, 0, 0, 0, 0, DateTimeKind.Utc), "Pending", 1199.85m, 79.99m },
                    { 8, "Electronics", new DateTime(2024, 8, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, "IndependentUser", 2, null, null, "LAP-001", "Laptop Pro 15", 1, "South", "Phone", new DateTime(2024, 8, 10, 0, 0, 0, 0, DateTimeKind.Utc), "Cancelled", 1299.99m, 1299.99m }
                });

            migrationBuilder.InsertData(
                table: "Sales",
                columns: new[] { "SaleId", "Category", "CreatedDate", "CustomerEmail", "CustomerName", "DiscountPercent", "EmployeeId", "LastModifiedDate", "Notes", "ProductCode", "ProductName", "Quantity", "Region", "SaleChannel", "SaleDate", "Status", "TotalAmount", "UnitPrice" },
                values: new object[,]
                {
                    { 9, "Furniture", new DateTime(2024, 9, 14, 0, 0, 0, 0, DateTimeKind.Utc), null, "Enterprise Co", 10m, 4, null, null, "FUR-030", "Standing Desk Electric", 4, "North", "Partner", new DateTime(2024, 9, 14, 0, 0, 0, 0, DateTimeKind.Utc), "Delivered", 2876.40m, 799.00m },
                    { 10, "Accessories", new DateTime(2024, 10, 22, 0, 0, 0, 0, DateTimeKind.Utc), null, "CallCenter Ltd", 5m, 2, null, null, "ACC-033", "Noise Cancelling Headset", 8, "East", "Online", new DateTime(2024, 10, 22, 0, 0, 0, 0, DateTimeKind.Utc), "Confirmed", 1519.92m, 199.99m }
                });

            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "TaskId", "ActualHours", "AssignedEmployeeId", "CreatedDate", "Description", "DueDate", "EstimatedHours", "LastModifiedDate", "Notes", "Priority", "Status", "Title" },
                values: new object[,]
                {
                    { 1, null, 1, new DateTime(2024, 1, 10, 0, 0, 0, 0, DateTimeKind.Utc), "Initialize the ASP.NET Core API project", new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, "High", "Completed", "Setup Project Structure" },
                    { 2, null, 1, new DateTime(2024, 1, 12, 0, 0, 0, 0, DateTimeKind.Utc), "Create SQL Server tables for all modules", new DateTime(2024, 1, 20, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, "High", "In Progress", "Design Database Schema" },
                    { 3, null, 2, new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Create REST endpoints for Sales management", new DateTime(2024, 2, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, "Medium", "Pending", "Build Sales CRUD API" },
                    { 4, null, 3, new DateTime(2024, 1, 16, 0, 0, 0, 0, DateTimeKind.Utc), "Conduct orientation for new sales team members", new DateTime(2024, 2, 5, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, "Medium", "Pending", "Onboard New Sales Reps" },
                    { 5, null, 4, new DateTime(2024, 1, 18, 0, 0, 0, 0, DateTimeKind.Utc), "Review and set Q1 sales targets for the team", new DateTime(2024, 2, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, "High", "Pending", "Q1 Sales Target Review" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "role-user-guid-002", "user-regular-guid-002" });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_EmployeeId",
                table: "AspNetUsers",
                column: "EmployeeId",
                unique: true,
                filter: "[EmployeeId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_Email",
                table: "Employees",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sales_EmployeeId",
                table: "Sales",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Sales_SaleDate",
                table: "Sales",
                column: "SaleDate");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_AssignedEmployeeId",
                table: "Tasks",
                column: "AssignedEmployeeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Sales");

            migrationBuilder.DropTable(
                name: "Tasks");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Employees");
        }
    }
}
