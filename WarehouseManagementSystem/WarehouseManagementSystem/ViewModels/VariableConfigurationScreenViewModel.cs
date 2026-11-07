using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using WarehouseManagementSystem.Commands;
using WarehouseManagementSystem.Models.PLC;
using WarehouseManagementSystem.Services.ADS;

namespace WarehouseManagementSystem.ViewModels
{
    public class VariableConfigurationScreenViewModel : INotifyPropertyChanged
    {
        #region Properties
        private AdsClientService _clientService;
        private PlcVariableView _selectedPlcVariable;

        public PlcVariableView SelectedPlcVariable
        {
            get { return _selectedPlcVariable; }
            set 
            { 
                _selectedPlcVariable = value; 
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedPlcVariable)));
            }
        }

        public ICommand SetSelectedVariable { get; set; }
        public ICommand AddVariablesToSubscribe { get; set; }
        public ICommand RemoveVariableFromSubscribe { get; set; }
        public ObservableCollection<TagTableView> AllTagTables { get; set; }
        public ObservableCollection<PlcVariableView> SubscribedPlcVariable { get; set; }
        #endregion

        #region Events
        public event PropertyChangedEventHandler PropertyChanged;
        #endregion

        #region Constructors
        public VariableConfigurationScreenViewModel()
        {
            App app = (App)Application.Current;
            _clientService = app?.AdsClient;
            SelectedPlcVariable = new PlcVariableView();
            SetSelectedVariable = new RelayCommand(SetSelectedVariableExecute, SetSelectedVariableCanExecute);
            AddVariablesToSubscribe = new RelayCommand(AddVariablesToSubscribeExecute, AddVariablesToSubscribeCanExecute);
            RemoveVariableFromSubscribe = new RelayCommand(RemoveVariableFromSubscribeExecute, RemoveVariableFromSubscribeCanExecute);
            AllTagTables = new ObservableCollection<TagTableView>();
            SubscribedPlcVariable = new ObservableCollection<PlcVariableView>();
            _ = InitializeAllVariables();
        }
        #endregion

        #region Command-Methods
        public void SetSelectedVariableExecute(object par)
        {

        }
        public bool SetSelectedVariableCanExecute(object par)
        {
            return true;
        }
        public void AddVariablesToSubscribeExecute(object par)
        {
            
        }
        public bool AddVariablesToSubscribeCanExecute(object par)
        {
            return AllTagTables.Count > 0;
        }
        public void RemoveVariableFromSubscribeExecute(object par)
        {

        }
        public bool RemoveVariableFromSubscribeCanExecute(object par)
        {
            return true;
        }
        #endregion

        #region Methods
        private async Task InitializeAllVariables()
        {
            if(_clientService is null)
            {
                MessageBox.Show("Error to get all Variables!\nClient Service is null!",
                                "Error Client Service",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error,
                                MessageBoxResult.OK);
                return;
            }

            ObservableCollection<TagTable>? resultAllTagtables = await _clientService.GetAllPlcVariables();
            if(resultAllTagtables is null)
            {
                return;
            }

            foreach(var tagTable in resultAllTagtables)
            {
                TagTableView convertedTagTable = new TagTableView(tagTable);
                foreach (PlcVariable plcVariable in convertedTagTable.TagTablePlcProject.SubVariables)
                {
                    PlcVariableView convertedPlcVariable = new PlcVariableView(plcVariable);
                    convertedTagTable.TagTableVariablesView.Add(convertedPlcVariable);
                    ConvertVariableToViewObject(convertedPlcVariable);
                }
                AllTagTables.Add(convertedTagTable);
            }
        }
        private void ConvertVariableToViewObject(PlcVariableView parentPlcVariable)
        {
            foreach(PlcVariable plcVariable in parentPlcVariable.PlcVariablePlcProject.SubVariables)
            {
                PlcVariableView convertedPlcVariable = new PlcVariableView(plcVariable);
                parentPlcVariable.SubVariablesView.Add(convertedPlcVariable);
                ConvertVariableToViewObject(convertedPlcVariable);
            }
        }
        #endregion

        #region Interface-Methods

        #endregion
    }
}
