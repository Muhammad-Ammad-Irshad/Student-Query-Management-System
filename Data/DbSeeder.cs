using Microsoft.AspNetCore.Identity;
using SQMS.Models;

namespace SQMS.Data
{
    public static class DbSeeder
    {
        public static void Seed(ApplicationDbContext context)
        {
            var passwordHasher = new PasswordHasher<User>();

            var departments = new[]
            {
                new Department
                {
                    Name = "Accounts",
                    Description = "Handles student fee and payment queries."
                },
                new Department
                {
                    Name = "Examinations",
                    Description = "Handles examination and result queries."
                },
                new Department
                {
                    Name = "Admissions",
                    Description = "Handles admission-related queries."
                },
                new Department
                {
                    Name = "Hostel",
                    Description = "Handles hostel and accommodation queries."
                }
            };

            foreach (var department in departments)
            {
                if (!context.Departments.Any(existing =>
                    existing.Name == department.Name))
                {
                    context.Departments.Add(department);
                }
            }

            context.SaveChanges();

            var categories = new[]
            {
                "Fees",
                "Results",
                "Admissions",
                "Hostel",
                "Timetable"
            };

            foreach (var categoryName in categories)
            {
                if (!context.QueryCategories.Any(category =>
                    category.Name == categoryName))
                {
                    context.QueryCategories.Add(new QueryCategory
                    {
                        Name = categoryName
                    });
                }
            }

            if (!context.Users.Any(user =>
                user.Email == "admin@sqms.edu"))
            {
                var admin = new User
                {
                    FullName = "SQMS Administrator",
                    Email = "admin@sqms.edu",
                    Role = UserRole.Admin,
                    IsActive = true
                };

                admin.PasswordHash = passwordHasher.HashPassword(admin, "Admin@123");
                context.Users.Add(admin);
            }

            context.SaveChanges();

            var departmentUsers = context.Departments
                .Where(department => departments
                    .Select(seedDepartment => seedDepartment.Name)
                    .Contains(department.Name))
                .ToList();

            foreach (var department in departmentUsers)
            {
                var emailPrefix = department.Name.ToLowerInvariant();

                if (!context.Users.Any(user =>
                    user.Email == $"staff.{emailPrefix}@sqms.edu"))
                {
                    var staff = new User
                    {
                        FullName = $"{department.Name} Staff",
                        Email = $"staff.{emailPrefix}@sqms.edu",
                        Role = UserRole.Staff,
                        DepartmentId = department.Id,
                        IsActive = true
                    };

                    staff.PasswordHash = passwordHasher.HashPassword(
                        staff,
                        "Staff@123");

                    context.Users.Add(staff);
                }
            }

            if (!context.Users.Any(user =>
                user.Email == "student@sqms.edu"))
            {
                var student = new User
                {
                    FullName = "Sample Student",
                    Email = "student@sqms.edu",
                    RegistrationNo = "STU-001",
                    Role = UserRole.Student,
                    IsActive = true
                };

                student.PasswordHash = passwordHasher.HashPassword(
                    student,
                    "Student@123");

                context.Users.Add(student);
            }

            context.SaveChanges();
        }
    }
}