using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnvVars.WpfApp.ViewModels
{
    public partial class EnvironmentVariableItemViewModel : ObservableObject
    {
        [ObservableProperty]
        private string name = string.Empty;

        [ObservableProperty]
        private string? value;

        [ObservableProperty]
        private string? comment;

        /// <summary>Оригинальное значение, чтобы отследить изменения.</summary>
        public string? OriginalValue { get; set; }
    }
}
