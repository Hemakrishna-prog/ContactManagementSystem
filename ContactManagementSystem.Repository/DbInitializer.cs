using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Threading;
using System.Threading.Tasks;

namespace ContactManagementSystem.Repository
{
    public class DbInitializer : IHostedService
    {
        private readonly IServiceProvider _serviceProvider;

        public DbInitializer(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

         public async Task StartAsync(CancellationToken cancellationToken)
        {
            using var scope = _serviceProvider.CreateScope();
            var services = scope.ServiceProvider;

            var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

             if (await userManager.FindByEmailAsync("one@gmail.com") == null)
            {
                var user = new IdentityUser
                {
                    UserName = "one",
                    Email = "one@gmail.com",
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(user, "User1@123");
            }

             if (await userManager.FindByEmailAsync("two@gmail.com") == null)
            {
                var user = new IdentityUser
                {
                    UserName = "two",
                    Email = "two@gmail.com",
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(user, "User2@123");
            }

         }
       public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
