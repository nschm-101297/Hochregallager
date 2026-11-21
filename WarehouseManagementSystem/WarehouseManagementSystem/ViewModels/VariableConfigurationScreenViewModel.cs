using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using WarehouseManagementSystem.Commands;
using WarehouseManagementSystem.Models.PLC;
using WarehouseManagementSystem.Services.ADS;
using WarehouseManagementSystem.Views;
using WarehouseManagementSystem.Views.UserControls;
using Xceed.Wpf.Toolkit.PropertyGrid.Attributes;

namespace WarehouseManagementSystem.ViewModels
{
    public class VariableConfigurationScreenViewModel : INotifyPropertyChanged
    {
        #region Properties
        private AdsClientService _clientService;
        private ListBox _referenceAllVariables;
        private ListBox _referenceSubscribedVariables;
        public ICommand MoveAllSelectedSubscribedVariables { get; set; }
        public ICommand MoveOneSelectedSubscribedVariable { get; set; }
        public ICommand MoveAllSelectedVariables { get; set; }
        public ICommand MoveOneSelectedVariable { get; set; }
        private ObservableCollection<TagTable> _allTagTables;

        public ObservableCollection<TagTable> AllTagTables
        {
            get { return _allTagTables; }
            set
            {
                _allTagTables = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AllTagTables)));
            }
        }

        private ObservableCollection<PlcVariableSubscribed> _subsricpedVariables;

        public ObservableCollection<PlcVariableSubscribed> SubscripedVariables
        {
            get { return _subsricpedVariables; }
            set
            {
                _subsricpedVariables = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SubscripedVariables)));
            }
        }
        #endregion

        #region Events
        public event PropertyChangedEventHandler PropertyChanged;
        #endregion

        #region Constructors
        public VariableConfigurationScreenViewModel()
        {
            App app = (App)Application.Current;
            _clientService = app?.AdsClient;
            _referenceAllVariables = null;
            _referenceSubscribedVariables = null;
            MoveAllSelectedSubscribedVariables = new RelayCommand(MoveAllSelectedSubscribedVariablesExecute, MoveAllSelectedSubscribedVariablesCanExecute);
            MoveOneSelectedSubscribedVariable = new RelayCommand(MoveOneSelectedSubscribedVariablesExecute, MoveOneSelectedSubscribedVariablesCanExecute);
            MoveAllSelectedVariables = new RelayCommand(MoveAllSelectedVariablesExecute, MoveAllSelectedVariablesCanExecute);
            MoveOneSelectedVariable = new RelayCommand(MoveOneSelectedVariablesExecute, MoveOneSelectedVariablesCanExecute);
            _ = InitializeAllVariables();
        }
        public VariableConfigurationScreenViewModel(VariableConfigurationScreen configurationScreen)
        {
            App app = (App)Application.Current;
            _clientService = app?.AdsClient;
            _referenceAllVariables = null;
            _referenceSubscribedVariables = null;
            MoveAllSelectedSubscribedVariables = new RelayCommand(MoveAllSelectedSubscribedVariablesExecute, MoveAllSelectedSubscribedVariablesCanExecute);
            MoveOneSelectedSubscribedVariable = new RelayCommand(MoveOneSelectedSubscribedVariablesExecute, MoveOneSelectedSubscribedVariablesCanExecute);
            MoveAllSelectedVariables = new RelayCommand(MoveAllSelectedVariablesExecute, MoveAllSelectedVariablesCanExecute);
            MoveOneSelectedVariable = new RelayCommand(MoveOneSelectedVariablesExecute, MoveOneSelectedVariablesCanExecute);
            _ = InitializeAllVariables();
        }
        #endregion

        #region Command-Methods
        public void MoveAllSelectedSubscribedVariablesExecute(object par)
        {
            var allSelectedPlcVariables = _referenceSubscribedVariables.SelectedItems.Cast<PlcVariableSubscribed>().ToList();

            foreach (PlcVariableSubscribed item in allSelectedPlcVariables)
            {
                PlcVariable normalVariable = new PlcVariable(item.VariableName, item.VariablePath,
                                                            item.NameParentVariable, item.DataTypeName, item.TagTableItem);
                TagTable normalVariableTagTable = AllTagTables.Where(tg => tg.VariableName == item.TagTableItem.VariableName).FirstOrDefault();
                if (normalVariableTagTable != null)
                {
                    normalVariableTagTable.SubVariables.Add(normalVariable);
                    SubscripedVariables.Remove(item);
                }
            }
        }
        public bool MoveAllSelectedSubscribedVariablesCanExecute(object par)
        {
            return _referenceSubscribedVariables?.SelectedItems.Count > 0;
        }
        public void MoveOneSelectedSubscribedVariablesExecute(object par)
        {
            PlcVariableSubscribed selectedSubscribedVariableConverted = _referenceSubscribedVariables.SelectedItem as PlcVariableSubscribed;
            if (selectedSubscribedVariableConverted is null)
            {
                MessageBox.Show("Converting selected item failed!",
                                "Converting selected item",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
                return;
            }
            PlcVariable normalVariable = new PlcVariable(selectedSubscribedVariableConverted.VariableName, selectedSubscribedVariableConverted.VariablePath,
                                                        selectedSubscribedVariableConverted.NameParentVariable, selectedSubscribedVariableConverted.DataTypeName,
                                                        selectedSubscribedVariableConverted.TagTableItem);
            TagTable normalVariableTagTable = AllTagTables.Where(tg => tg.VariableName == selectedSubscribedVariableConverted.TagTableItem.VariableName).FirstOrDefault();
            if (normalVariableTagTable != null)
            {
                normalVariableTagTable.SubVariables.Add(normalVariable);
                SubscripedVariables.Remove(selectedSubscribedVariableConverted);
            }
        }
        public bool MoveOneSelectedSubscribedVariablesCanExecute(object par)
        {
            return _referenceSubscribedVariables?.SelectedItems.Count == 1;
        }
        public void MoveAllSelectedVariablesExecute(object par)
        {
            var allSelectedPlcVariables = _referenceAllVariables.SelectedItems.Cast<PlcVariable>().ToList();

            foreach (PlcVariable item in allSelectedPlcVariables)
            {
                PlcVariableSubscribed subscribingVariable = new PlcVariableSubscribed(item);
                TagTable normalVariableTagTable = AllTagTables.Where(tg => tg.VariableName == item.TagTableItem.VariableName).FirstOrDefault();
                if (normalVariableTagTable != null)
                {
                    SubscripedVariables.Add(subscribingVariable);
                    normalVariableTagTable.SubVariables.Remove(item);
                }
            }
        }
        public bool MoveAllSelectedVariablesCanExecute(object par)
        {
            return _referenceAllVariables?.SelectedItems.Count > 0;
        }
        public void MoveOneSelectedVariablesExecute(object par)
        {
            PlcVariable selectedVariableConverted = _referenceAllVariables.SelectedItem as PlcVariable;
            if (selectedVariableConverted is null)
            {
                MessageBox.Show("Converting selected item failed!",
                                "Converting selected item",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
                return;
            }
            PlcVariableSubscribed subscribingVariable = new PlcVariableSubscribed(selectedVariableConverted);
            TagTable normalVariableTagTable = AllTagTables.Where(tg => tg.VariableName == selectedVariableConverted.TagTableItem.VariableName).FirstOrDefault();
            if (normalVariableTagTable != null)
            {
                SubscripedVariables.Add(subscribingVariable);
                normalVariableTagTable.SubVariables.Remove(selectedVariableConverted);
            }
        }
        public bool MoveOneSelectedVariablesCanExecute(object par)
        {
            return _referenceAllVariables?.SelectedItems.Count == 1;
        }
        #endregion

        #region Methods
        private void GetReferenceListBoxelements(VariableConfigurationScreen userControl)
        {
            Grid mainContainer = userControl.Content as Grid;
            if (mainContainer is null)
            {
                MessageBox.Show("Main container isn't found propably",
                                "Error main container",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
                return;
            }

            ListBox referenceAllVariables = mainContainer.Children.OfType<ListBox>().Where(lb => lb.Name == "lbxAllVariables").First();
            ListBox referenceSubscribedVariables = mainContainer.Children.OfType<ListBox>().Where(lb => lb.Name == "lbxSubscribedVariables").First();

            if (referenceAllVariables != null)
            {
                _referenceAllVariables = referenceAllVariables;
            }
            else
            {
                MessageBox.Show("Listbox all variables isn't found propably",
                                "Error all variables",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
            if (referenceSubscribedVariables != null)
            {
                _referenceSubscribedVariables = referenceSubscribedVariables;
            }
            else
            {
                MessageBox.Show("Listbox subsribed variable isn't found propably",
                                "Error subscribed variables",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }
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
                TagTable tagTableItem = new TagTable(tagTable.VariableName);
                AllTagTables.Add(tagTableItem);
            }
        }
        #endregion

        #region Interface-Methods

        #endregion
    }
}
