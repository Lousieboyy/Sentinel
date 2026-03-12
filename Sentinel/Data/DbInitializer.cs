using Sentinel.Models;
using Sentinel.Data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Sentinel.Data
{
    public static class DbInitializer
    {
        public static void Seed(AppDbContext context)
        {
            // Ensure the database is created before seeding
            context.Database.EnsureCreated();

            if (context.Incidents.Any()) return;

            var incidents = new List<IncidentReport>();

            for (int i = 1; i <= 50; i++)
            {
                incidents.Add(new IncidentReport
                {
                    Title = $"Incident #{i}",
                    Description = $"Heavy infrastructure damage reported in sector {i}.",
                    Category = i % 2 == 0 ? "Roadwork" : "General",
                    Severity = SeverityLevel.Low,
                    Status = IncidentStatus.Pending,
                    CreatedAt = DateTime.UtcNow.AddHours(-i)
                });
            }

            context.Incidents.AddRange(incidents);
            context.SaveChanges();
        }
    }
}