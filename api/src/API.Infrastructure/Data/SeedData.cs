using API.Domain.Entities;
using API.Domain.Enums;
using API.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace API.Infrastructure.Data;

public static class SeedData
{
    public static async Task SeedAsync(AppDbContext dbContext)
    {
        if (!await dbContext.Users.AnyAsync())
        {
            var admin = User.Create(
                "Hasan",
                "admin@example.com",
                BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                Role.Admin
            );

            var ahmad = User.Create(
                "Ahmad Hassan",
                "ahmad@example.com",
                BCrypt.Net.BCrypt.HashPassword("User@123"),
                Role.User
            );

            var sara = User.Create(
                "Sara Ali",
                "sara@example.com",
                BCrypt.Net.BCrypt.HashPassword("User@123"),
                Role.User
            );

            var omar = User.Create(
                "Omar Khalid",
                "omar@example.com",
                BCrypt.Net.BCrypt.HashPassword("User@123"),
                Role.User
            );

            await dbContext.Users.AddRangeAsync(admin, ahmad, sara, omar);
            await dbContext.SaveChangesAsync();

            if (!await dbContext.Tasks.AnyAsync())
            {
                var tasks = new List<TaskItem>
                {
                    TaskItem.Create("Setup project architecture", "Initialize the project with Clean Architecture pattern", admin.Id, admin.Id),
                    TaskItem.Create("Configure CI/CD pipeline", "Set up GitHub Actions for automated build and deploy", admin.Id, admin.Id),
                    TaskItem.Create("Implement user authentication", "Add JWT authentication and role-based access control", ahmad.Id, admin.Id),
                    TaskItem.Create("Build user registration form", "Create registration page with validation", ahmad.Id, admin.Id),
                    TaskItem.Create("Design task management UI", "Create responsive Angular components for task management", sara.Id, admin.Id),
                    TaskItem.Create("Implement task dashboard", "Build dashboard with task statistics and charts", sara.Id, admin.Id),
                    TaskItem.Create("Add pagination to task list", "Implement server-side pagination for the tasks endpoint", omar.Id, admin.Id),
                    TaskItem.Create("Write API integration tests", "Add integration tests for all controller endpoints", omar.Id, admin.Id),
                    TaskItem.Create("Implement search functionality", "Add full-text search for tasks by title and description", ahmad.Id, admin.Id),
                    TaskItem.Create("Add email notifications", "Send email alerts when tasks are assigned or updated", sara.Id, admin.Id),
                    TaskItem.Create("Create user profile page", "Build profile page with avatar upload and settings", omar.Id, admin.Id),
                    TaskItem.Create("Implement soft delete", "Add soft delete support for tasks instead of hard delete", sara.Id, omar.Id),
                    TaskItem.Create("Add task priority levels", "Implement High, Medium, Low priority for tasks", ahmad.Id, omar.Id),
                    TaskItem.Create("Setup Serilog structured logging", "Configure Serilog with file and console sinks", omar.Id, admin.Id),
                    TaskItem.Create("Write API documentation", "Complete Swagger/OpenAPI documentation for all endpoints", admin.Id, sara.Id),
                };

                tasks[0].UpdateStatus(TaskItemStatus.Completed);
                tasks[1].UpdateStatus(TaskItemStatus.Completed);
                tasks[2].UpdateStatus(TaskItemStatus.InProgress);
                tasks[3].UpdateStatus(TaskItemStatus.InProgress);
                tasks[4].UpdateStatus(TaskItemStatus.InProgress);
                tasks[5].UpdateStatus(TaskItemStatus.Pending);
                tasks[6].UpdateStatus(TaskItemStatus.Pending);
                tasks[7].UpdateStatus(TaskItemStatus.InProgress);
                tasks[8].UpdateStatus(TaskItemStatus.Pending);
                tasks[9].UpdateStatus(TaskItemStatus.Cancelled);
                tasks[10].UpdateStatus(TaskItemStatus.Pending);
                tasks[11].UpdateStatus(TaskItemStatus.InProgress);
                tasks[12].UpdateStatus(TaskItemStatus.Pending);
                tasks[13].UpdateStatus(TaskItemStatus.Completed);
                tasks[14].UpdateStatus(TaskItemStatus.InProgress);

                await dbContext.Tasks.AddRangeAsync(tasks);
                await dbContext.SaveChangesAsync();
            }
        }
    }
}
