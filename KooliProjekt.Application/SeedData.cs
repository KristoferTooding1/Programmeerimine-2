using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application
{
    public static class SeedData
    {
        // Testkasutajate parool (ainult arenduseks)
        public const string DefaultPassword = "Parool123!";

        // Varasemalt loodud töötajatel on kehtetu parooliräsi ja puudub admin.
        // Parandame need, et JWT sisselogimist saaks testida.
        private static void SeedPasswords(ApplicationDbContext context)
        {
            var employees = context.Employees.OrderBy(e => e.Id).ToList();
            if (employees.Count == 0)
            {
                return;
            }

            foreach (var employee in employees.Where(e => !PasswordHelper.IsValidHash(e.PasswordHash)))
            {
                employee.PasswordHash = PasswordHelper.Hash(DefaultPassword);
            }

            if (!employees.Any(e => e.Role == "Admin"))
            {
                employees[0].Role = "Admin";
            }

            context.SaveChanges();
        }

        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            if (!context.OperationTypes.Any())
            {
                for (int i = 1; i <= 35; i++)
                {
                    context.OperationTypes.Add(new OperationType
                    {
                        Name = i % 3 == 0 ? "Korrapärane hooldus" : i % 3 == 1 ? "Veermiku remont" : "Elektritööd",
                        Description = $"Standardne tehnohooldusprotseduur etapi koodiga {100 + i}."
                    });
                }
                context.SaveChanges();
            }

            if (!context.Employees.Any())
            {
                for (int i = 1; i <= 35; i++)
                {
                    context.Employees.Add(new Employee
                    {
                        FirstName = $"Mehaanik{i}",
                        LastName = i % 2 == 0 ? "Sepp" : "Kask",
                        Email = $"mehaanik{i}@kooliprojekt.ee",
                        PasswordHash = PasswordHelper.Hash(DefaultPassword),
                        Role = i == 1 ? "Admin" : "Mechanic"
                    });
                }
                context.SaveChanges();
            }

            SeedPasswords(context);

            if (!context.Cars.Any())
            {
                string[] makes = { "Volkswagen", "Audi", "BMW", "Toyota", "Ford" };
                string[] models = { "Golf", "A6", "320i", "Corolla", "Focus" };

                for (int i = 1; i <= 35; i++)
                {
                    context.Cars.Add(new Car
                    {
                        Make = makes[i % makes.Length],
                        Model = models[i % models.Length],
                        RegNum = $"{100 + i} ABC"
                    });
                }
                context.SaveChanges();
            }

            if (!context.Operations.Any())
            {
                var carId = context.Cars.First().Id;
                var employeeId = context.Employees.First().Id;
                var operationTypeId = context.OperationTypes.First().Id;

                string[] statuses = { "Teostatud", "Töös", "Ootel" };

                for (int i = 1; i <= 35; i++)
                {
                    context.Operations.Add(new Operation
                    {
                        Date = DateTime.Now.AddDays(-i),
                        Status = statuses[i % statuses.Length],
                        Cost = 45.50m + (i * 10m),
                        CarId = carId,
                        EmployeeId = employeeId,
                        OperationTypeId = operationTypeId
                    });
                }
                context.SaveChanges();
            }
        }
    }
}
