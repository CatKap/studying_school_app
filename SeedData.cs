using SchoolApp.Models;
using SchoolApp.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SchoolApp.Data
{
    public static class SeedData
    {
        public static void Initialize(SchoolContext context)
        {
            if (context.Users.Any())
                return;

            // Группы
            var group1 = new Group { Name = "Группа 1" };
            var group2 = new Group { Name = "Группа 2" };
            context.Groups.AddRange(group1, group2);
            context.SaveChanges();

            // Пользователи
            var teacher1 = new User
            {
                Username = "teacher1",
                PasswordHash = PasswordHelper.HashPassword("1"),
                Role = "Teacher"
            };

            var student1 = new User
            {
                Username = "student1",
                PasswordHash = PasswordHelper.HashPassword("1"),
                Role = "Student",
                Group = group1
            };

            var student2 = new User
            {
                Username = "student2",
                PasswordHash = PasswordHelper.HashPassword("1"),
                Role = "Student",
                Group = group2
            };

            context.Users.AddRange(teacher1, student1, student2);
            context.SaveChanges();

            // Создаём реальные предметы
            var math = new Subject
            {
                Name = "Математика",
                LastControlDate = DateTime.UtcNow.AddDays(-7)
            };

            var history = new Subject
            {
                Name = "История",
                LastControlDate = DateTime.UtcNow.AddDays(-3)
            };

            var physics = new Subject
            {
                Name = "Физика",
                LastControlDate = DateTime.UtcNow.AddDays(-4)
            };

            context.Subjects.AddRange(math, history, physics);
            context.SaveChanges();

            // План учебных предметов
            var plannedMath = new PlannedSubject { Subject = math, Group = group1, LastControlDate = math.LastControlDate };
            var plannedHistory = new PlannedSubject { Subject = history, Group = group1, LastControlDate = history.LastControlDate };
            var plannedPhysics = new PlannedSubject { Subject = physics, Group = group2, LastControlDate = physics.LastControlDate };

            context.PlannedSubjects.AddRange(plannedMath, plannedHistory, plannedPhysics);
            context.SaveChanges();

            // Оценки
            var grades = new List<Grade>
            {
                new Grade
                {
                    Student = student1,
                    PlannedSubject = plannedMath,
                    Score100 = 85,
                    Date = DateTime.UtcNow.AddDays(-1)
                },
                new Grade
                {
                    Student = student1,
                    PlannedSubject = plannedHistory,
                    Score100 = 92,
                    Date = DateTime.UtcNow.AddDays(-2)
                },
                new Grade
                {
                    Student = student2,
                    PlannedSubject = plannedPhysics,
                    Score100 = 55, // должник
                    Date = DateTime.UtcNow.AddDays(-1)
                }
            };

            context.Grades.AddRange(grades);
            context.SaveChanges();
        }
    }
}
