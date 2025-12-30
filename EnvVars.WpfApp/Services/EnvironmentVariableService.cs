using EnvVars.WpfApp.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnvVars.WpfApp.Services
{
    public class EnvironmentVariableService : IEnvironmentVariableService
    {
        private readonly ILogger<EnvironmentVariableService> _logger;

        public EnvironmentVariableService(ILogger<EnvironmentVariableService> logger)
        {
            _logger = logger;
        }

        public Task<IReadOnlyList<EnvironmentVariableModel>> LoadAsync(IEnumerable<string> variableNames)
        {
            var list = new List<EnvironmentVariableModel>();

            foreach (var name in variableNames)
            {
                var value = Environment.GetEnvironmentVariable(name, EnvironmentVariableTarget.User);

                list.Add(new EnvironmentVariableModel
                {
                    Name = name,
                    Value = value,
                    Comment = string.Empty
                });
            }

            return Task.FromResult<IReadOnlyList<EnvironmentVariableModel>>(list);
        }

        public Task SetValueAsync(string name, string? newValue)
        {
            var oldValue = Environment.GetEnvironmentVariable(name, EnvironmentVariableTarget.User);

            Environment.SetEnvironmentVariable(name, newValue, EnvironmentVariableTarget.User);

            _logger.LogInformation(
                "Environment variable changed: {Name} | Old='{Old}' | New='{New}'",
                name,
                oldValue ?? string.Empty,
                newValue ?? string.Empty);

            return Task.CompletedTask;
        }
    }
}
