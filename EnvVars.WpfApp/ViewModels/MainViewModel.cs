using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EnvVars.WpfApp.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnvVars.WpfApp.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly IConfiguration _configuration;
        private readonly IEnvironmentVariableService _envService;
        private readonly ILogger<MainViewModel> _logger;

        public ObservableCollection<EnvironmentVariableItemViewModel> Items { get; } = new();

        [ObservableProperty]
        private bool isBusy;

        [ObservableProperty]
        private string statusMessage = string.Empty;

        public MainViewModel(
            IConfiguration configuration,
            IEnvironmentVariableService envService,
            ILogger<MainViewModel> logger)
        {
            _configuration = configuration;
            _envService = envService;
            _logger = logger;
        }

        public async Task InitializeAsync()
        {
            try
            {
                IsBusy = true;
                StatusMessage = "Загрузка переменных среды...";

                var variableNames = _configuration
                    .GetSection("EnvironmentVariables")
                    .Get<string[]>() ?? Array.Empty<string>();

                var models = await _envService.LoadAsync(variableNames);

                Items.Clear();
                foreach (var model in models)
                {
                    var vm = new EnvironmentVariableItemViewModel
                    {
                        Name = model.Name,
                        Value = model.Value,
                        Comment = model.Comment,
                        OriginalValue = model.Value
                    };
                    Items.Add(vm);
                }

                await Task.Delay(1200);

                StatusMessage = "Загрузка переменных среды завершена";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка инициализации MainViewModel");
                StatusMessage = "Ошибка загрузки переменных. Подробности в логах.";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            try
            {
                IsBusy = true;
                StatusMessage = "Сохранение изменений...";


                foreach (var item in Items)
                {
                    if (item.OriginalValue != item.Value)
                    {
                        await _envService.SetValueAsync(item.Name, item.Value);
                        item.OriginalValue = item.Value;
                    }
                }
                await Task.Delay(1200);

                StatusMessage = "Изменения сохранены.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при сохранении переменных среды");
                StatusMessage = "Ошибка при сохранении. Подробности в логах.";
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
