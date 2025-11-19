using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace HealthcareManagment.EntityFrameworkCore;

public static class HealthcareManagmentDbContextConfigurer
{
    public static void Configure(DbContextOptionsBuilder<HealthcareManagmentDbContext> builder, string connectionString)
    {
        builder.UseSqlServer(connectionString);
    }

    public static void Configure(DbContextOptionsBuilder<HealthcareManagmentDbContext> builder, DbConnection connection)
    {
        builder.UseSqlServer(connection);
    }
}
