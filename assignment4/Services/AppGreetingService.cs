using Microsoft.Extensions.Configuration;

namespace assignment4.Services
{
    public class AppGreetingService : IAppGreetingService
    {
        private readonly IConfiguration _configuration;

        public AppGreetingService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GetGreeting()
        {
            return _configuration["AppSettings:Greeting"];
        }
    }
}
