using EnvVars.WpfApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnvVars.WpfApp.Services
{
    public interface IEnvironmentVariableService
    {
        Task<IReadOnlyList<EnvironmentVariableModel>> LoadAsync(IEnumerable<string> variableNames);
        Task SetValueAsync(string name, string? newValue);
    }
}
