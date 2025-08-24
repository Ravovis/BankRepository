using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace BankingRepository.Integration.Tests.TestFixtures;

public class BankingRepositoryWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var testDbName = $"BankingRepositoryTest_{Guid.NewGuid():N}";

        builder.UseEnvironment("Testing");

        builder.UseSetting("ConnectionStrings:DefaultConnection",
            $"Server=(localdb)\\mssqllocaldb;Database={testDbName};Trusted_Connection=true;MultipleActiveResultSets=true");
    }
}