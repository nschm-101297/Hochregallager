using Microsoft.Extensions.Configuration;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Windows;
using WarehouseManagementSystem.Services.ADS;
using WarehouseManagementSystem.Services.Database;
using WarehouseManagementSystem.Services.Orders;
using WarehouseManagementSystem.Services.Warehouse;
using WarehouseManagementSystem.Services.PLC;
using WarehouseManagementSystem.ViewModels;
using WarehouseManagementSystem.Views;
using System.Collections.ObjectModel;
using WarehouseManagementSystem.Models.PLC;
using WarehouseManagementSystem.Services.FileHandling;
using System.Security.Cryptography.Xml;

namespace WarehouseManagementSystem
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        #region Properties
        public AdsClientService AdsClient { get; set; }
        public DatabaseService DatabaseClient { get; set; }
        public WarehouseStoragePlaceService StoragePlaceService { get; set; }
        public OrderManagementService OrderManagementServiceClient { get; set; }
        public ValueChangedEventHandlerService PLCVariableValueChangedService { get; set; }
        public static IConfiguration Configuration { get; private set; } = null!;
        #endregion

        #region Events

        #endregion

        #region Constructors
        public App()
        {
            AdsClient = new AdsClientService();
        }

        #endregion

        #region Command-Methods

        #endregion

        #region Methods
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            Configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile(
                path: "appsettings.json",
                optional: false,
                reloadOnChange: true)
            .Build();

            AdsClient.ClientConnect("199.4.42.250.1.1",851);
            DatabaseClient = new DatabaseService();
            StoragePlaceService = new WarehouseStoragePlaceService();
            OrderManagementServiceClient = new OrderManagementService();
            _ = LoadAllSubscribedVariables();
            MainWindow mainWindow = new MainWindow();
            MainWindow = mainWindow;
            mainWindow.Show();
        }
        protected override void OnExit(ExitEventArgs e)
        {
            try
            {
                SaveSubscribedVariablesToFileService fileService = new SaveSubscribedVariablesToFileService();
                fileService.WriteAllSubscribedVariables(PLCVariableValueChangedService.AllReadSubscribingVariables, @"C:\LocalProjects\Beckhoff\Hochregallager\savedPlcVariableSubscription.json")
                    .GetAwaiter()
                    .GetResult();
            }
            finally
            {
                AdsClient.Dispose();
                base.OnExit(e);
            }
        }
        private async Task LoadAllSubscribedVariables()
        {
            SaveSubscribedVariablesToFileService fileService = new SaveSubscribedVariablesToFileService();
            ObservableCollection<PlcVariableSubscribed> allReadSubscribedVariables = await fileService.ReadAllSubscribedVariables(@"C:\LocalProjects\Beckhoff\Hochregallager\savedPlcVariableSubscription.json");
            if (allReadSubscribedVariables == null)
            {
                return;
            }
            PLCVariableValueChangedService = new ValueChangedEventHandlerService(allReadSubscribedVariables, DatabaseClient);

            foreach (PlcVariableSubscribed plcVariableForSubscription in allReadSubscribedVariables)
            {
                switch (plcVariableForSubscription.SubscribedValueChangedReaction)
                {
                    case ValueChangedReaction.None:
                        break;
                    case ValueChangedReaction.DatabaseRequest:
                        AdsClient.SubscribePlcVariable(plcVariableForSubscription, PLCVariableValueChangedService.ValueChanged_DatabaseRequest);
                        break;
                    case ValueChangedReaction.DatabaseWritting:
                        AdsClient.SubscribePlcVariable(plcVariableForSubscription, PLCVariableValueChangedService.ValueChanged_DatabaseWritting);
                        break;
                }
            }
        }
        #endregion

        #region Interface-Methods

        #endregion
    }

}
