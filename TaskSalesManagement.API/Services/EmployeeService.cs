// Services/EmployeeService.cs
// Updated: Inject UserManager to create Identity user
// when a new employee is added. Employee can then log
// in using the same email and password.

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TaskSalesManagement.API.Common;
using TaskSalesManagement.API.Data;
using TaskSalesManagement.API.DTOs.Employee;
using TaskSalesManagement.API.Interfaces;
using TaskSalesManagement.API.Models;

namespace TaskSalesManagement.API.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public EmployeeService(
            AppDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ─────────────────────────────────────────────
        // GET ALL EMPLOYEES WITH PAGINATION
        // ─────────────────────────────────────────────
        public async Task<PagedResult<EmployeeResponseDto>>
            GetAllEmployeesAsync(PaginationParams pagination)
        {
            var query = _context.Employees
                .Include(e => e.Tasks)
                .OrderBy(e => e.Name)
                .AsQueryable();

            var totalCount = await query.CountAsync();

            var employees = await query
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .ToListAsync();

            return PagedResult<EmployeeResponseDto>.Create(
                employees.Select(MapToResponseDto),
                totalCount,
                pagination.PageNumber,
                pagination.PageSize);
        }

        // ─────────────────────────────────────────────
        // GET EMPLOYEE BY ID
        // ─────────────────────────────────────────────
        public async Task<EmployeeResponseDto?> GetEmployeeByIdAsync(int id)
        {
            var employee = await _context.Employees
                .Include(e => e.Tasks)
                .FirstOrDefaultAsync(e => e.EmployeeId == id);

            return employee == null ? null : MapToResponseDto(employee);
        }

        // ─────────────────────────────────────────────
        // GET SUMMARIES
        // ─────────────────────────────────────────────
        public async Task<IEnumerable<EmployeeSummaryDto>>
            GetEmployeeSummariesAsync()
        {
            return await _context.Employees
                .Where(e => e.IsActive)
                .OrderBy(e => e.Name)
                .Select(e => new EmployeeSummaryDto
                {
                    EmployeeId = e.EmployeeId,
                    Name = e.Name,
                    Department = e.Department,
                    JobTitle = e.JobTitle,
                    IsActive = e.IsActive
                })
                .ToListAsync();
        }

        // ─────────────────────────────────────────────
        // GET ACTIVE EMPLOYEES ONLY
        // ─────────────────────────────────────────────
        public async Task<IEnumerable<EmployeeResponseDto>>
            GetActiveEmployeesAsync()
        {
            var employees = await _context.Employees
                .Include(e => e.Tasks)
                .Where(e => e.IsActive)
                .OrderBy(e => e.Department)
                .ThenBy(e => e.Name)
                .ToListAsync();

            return employees.Select(MapToResponseDto);
        }

        // ─────────────────────────────────────────────
        // SEARCH EMPLOYEES
        // ─────────────────────────────────────────────
        public async Task<IEnumerable<EmployeeResponseDto>>
            SearchEmployeesAsync(string searchTerm)
        {
            var term = searchTerm.ToLower().Trim();

            var employees = await _context.Employees
                .Include(e => e.Tasks)
                .Where(e =>
                    e.Name.ToLower().Contains(term) ||
                    e.Department.ToLower().Contains(term) ||
                    e.Email.ToLower().Contains(term) ||
                    (e.JobTitle != null &&
                     e.JobTitle.ToLower().Contains(term)))
                .OrderBy(e => e.Name)
                .ToListAsync();

            return employees.Select(MapToResponseDto);
        }

        // ─────────────────────────────────────────────
        // CREATE EMPLOYEE
        // Steps:
        //   1. Check email uniqueness in Employees table
        //   2. Create Employee record in SQL Server
        //   3. Create Identity user (ApplicationUser) with
        //      the same email and provided password
        //   4. Link Identity user to Employee via EmployeeId
        //   5. Assign role in AspNetUserRoles
        // ─────────────────────────────────────────────
        public async Task<EmployeeResponseDto> CreateEmployeeAsync(
            CreateEmployeeDto createDto)
        {
            // ── Step 1: Create Employee record ────────
            var employee = new Employee
            {
                Name = createDto.Name,
                Email = createDto.Email.ToLower().Trim(),
                Phone = createDto.Phone,
                Department = createDto.Department,
                JobTitle = createDto.JobTitle,
                Role = createDto.Role,
                JoiningDate = createDto.JoiningDate,
                Salary = createDto.Salary ?? 0m,
                IsActive = true,
                CreatedDate = DateTime.UtcNow,
                LastModifiedDate = DateTime.UtcNow
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            // ── Step 2: Create Identity user ──────────
            // Map employee role to Identity role
            // "Admin"/"Manager"/"Staff" → mapped to
            // "Admin" or "User" in Identity
            var identityRole = createDto.Role == "Admin"
                ? "Admin" : "User";

            var appUser = new ApplicationUser
            {
                UserName = createDto.Email.ToLower().Trim(),
                Email = createDto.Email.ToLower().Trim(),
                FullName = createDto.Name,
                Role = identityRole,
                EmployeeId = employee.EmployeeId,
                IsActive = true,
                EmailConfirmed = true,
                CreatedDate = DateTime.UtcNow
            };

            var createResult = await _userManager
                .CreateAsync(appUser, createDto.Password);

            if (!createResult.Succeeded)
            {
                // If Identity user creation fails,
                // roll back the employee record
                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();

                var errors = string.Join(", ",
                    createResult.Errors.Select(e => e.Description));

                throw new InvalidOperationException(
                    $"Employee saved but login account failed: {errors}");
            }

            // ── Step 3: Assign role ───────────────────
            await _userManager.AddToRoleAsync(appUser, identityRole);

            return MapToResponseDto(employee);
        }

        // ─────────────────────────────────────────────
        // UPDATE EMPLOYEE
        // ─────────────────────────────────────────────
        public async Task<EmployeeResponseDto?> UpdateEmployeeAsync(
            int id, UpdateEmployeeDto updateDto)
        {
            var employee = await _context.Employees
                .Include(e => e.Tasks)
                .FirstOrDefaultAsync(e => e.EmployeeId == id);

            if (employee == null) return null;

            employee.Name = updateDto.Name;
            employee.Email = updateDto.Email.ToLower().Trim();
            employee.Phone = updateDto.Phone;
            employee.Department = updateDto.Department;
            employee.JobTitle = updateDto.JobTitle;
            employee.Role = updateDto.Role;
            employee.JoiningDate = updateDto.JoiningDate;
            employee.TerminationDate = updateDto.TerminationDate;
            employee.Salary = updateDto.Salary;
            employee.IsActive = updateDto.IsActive;
            employee.LastModifiedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return MapToResponseDto(employee);
        }

        // ─────────────────────────────────────────────
        // DEACTIVATE (soft delete)
        // ─────────────────────────────────────────────
        public async Task<bool> DeactivateEmployeeAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return false;

            employee.IsActive = false;
            employee.TerminationDate = DateTime.UtcNow;
            employee.LastModifiedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            // Also deactivate the linked Identity user
            var appUser = await _userManager.Users
                .FirstOrDefaultAsync(u => u.EmployeeId == id);

            if (appUser != null)
            {
                appUser.IsActive = false;
                await _userManager.UpdateAsync(appUser);
            }

            return true;
        }

        // ─────────────────────────────────────────────
        // DELETE (hard delete)
        // ─────────────────────────────────────────────
        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return false;

            // Check for linked sales
            var hasSales = await _context.Sales
                .AnyAsync(s => s.EmployeeId == id);
            if (hasSales)
                throw new InvalidOperationException(
                    "Cannot delete employee. " +
                    "They have existing sales records.");

            // Check for linked tasks
            var hasTasks = await _context.Tasks
                .AnyAsync(t => t.AssignedEmployeeId == id);
            if (hasTasks)
                throw new InvalidOperationException(
                    "Cannot delete employee. " +
                    "They have assigned tasks.");

            // Delete linked Identity user first
            var appUser = await _userManager.Users
                .FirstOrDefaultAsync(u => u.EmployeeId == id);

            if (appUser != null)
                await _userManager.DeleteAsync(appUser);

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            return true;
        }

        // ─────────────────────────────────────────────
        // EMAIL UNIQUENESS CHECK
        // ─────────────────────────────────────────────
        public async Task<bool> EmailExistsAsync(
            string email, int? excludeEmployeeId = null)
        {
            var normalizedEmail = email.ToLower().Trim();

            return await _context.Employees
                .AnyAsync(e =>
                    e.Email == normalizedEmail &&
                    (excludeEmployeeId == null ||
                     e.EmployeeId != excludeEmployeeId));
        }

        // ─────────────────────────────────────────────
        // PRIVATE: Model → DTO
        // ─────────────────────────────────────────────
        private static EmployeeResponseDto MapToResponseDto(
            Employee employee)
        {
            return new EmployeeResponseDto
            {
                EmployeeId = employee.EmployeeId,
                Name = employee.Name,
                Email = employee.Email,
                Phone = employee.Phone,
                Department = employee.Department,
                JobTitle = employee.JobTitle,
                Role = employee.Role,
                JoiningDate = employee.JoiningDate,
                TerminationDate = employee.TerminationDate,
                Salary = employee.Salary,
                IsActive = employee.IsActive,
                CreatedDate = employee.CreatedDate,
                LastModifiedDate = employee.LastModifiedDate,
                TotalTasksAssigned = employee.Tasks?.Count ?? 0
            };
        }
    }
}