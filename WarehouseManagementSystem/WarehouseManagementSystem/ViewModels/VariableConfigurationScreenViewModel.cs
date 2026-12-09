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
using System.Windows.Media;
using System.Windows.Navigation;
using TwinCAT.Ads;
using WarehouseManagementSystem.Commands;
using WarehouseManagementSystem.Models.PLC;
using WarehouseManagementSystem.Services.ADS;
using WarehouseManagementSystem.Services.PLC;
using WarehouseManagementSystem.Views;
using WarehouseManagementSystem.Views.UserControls;
using Xceed.Wpf.Toolkit.PropertyGrid.Attributes;

namespace WarehouseManagementSystem.ViewModels
{
    public class VariableConfigurationScreenViewModel : INotifyPropertyChanged
    {
        #region Properties
        private AdsClientService _clientService;
        private ValueChangedEventHandlerService _valueChangedEventHandlerService;
        private ListBox _referenceAllVariables;
        private ListBox _referenceSubscribedVariables;
        public ICommand MoveAllSelectedSubscribedVariables { get; set; }
        public ICommand MoveAllSelectedVariables { get; set; }
        public ICommand SubscribeVariables { get; set; }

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

        public ObservableCollection<PlcVariableSubscribed> SubscripedVariables
        {
            get { return _valueChangedEventHandlerService?.AllReadSubscribingVariables; }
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
            _valueChangedEventHandlerService = app?.PLCVariableValueChangedService;
            _referenceAllVariables = null;
            _referenceSubscribedVariables = null;
            AllTagTables = new ObservableCollection<TagTable>();
            MoveAllSelectedSubscribedVariables = new RelayCommand(MoveAllSelectedSubscribedVariablesExecute, MoveAllSelectedSubscribedVariablesCanExecute);
            MoveAllSelectedVariables = new RelayCommand(MoveAllSelectedVariablesExecute, MoveAllSelectedVariablesCanExecute);
            _ = InitializeAllVariables();
        }
        public VariableConfigurationScreenViewModel(VariableConfigurationScreen configurationScreen)
        {
            App app = (App)Application.Current;
            _clientService = app?.AdsClient;
            _referenceAllVariables = null;
            _referenceSubscribedVariables = null;
            AllTagTables = new ObservableCollection<TagTable>();
            MoveAllSelectedSubscribedVariables = new RelayCommand(MoveAllSelectedSubscribedVariablesExecute, MoveAllSelectedSubscribedVariablesCanExecute);
            MoveAllSelectedVariables = new RelayCommand(MoveAllSelectedVariablesExecute, MoveAllSelectedVariablesCanExecute);
            _ = InitializeAllVariables();
        }
        #endregion

        #region Command-Methods
        public void MoveAllSelectedSubscribedVariablesExecute(object par)
        {
            if(_referenceSubscribedVariables == null)
            {
                VariableConfigurationScreen configurationScreen = par as VariableConfigurationScreen;
                if(configurationScreen is null)
                {
                    return;
                }
                GetReferenceListBoxelements(configurationScreen);
            }
            var allSelectedPlcVariables = _referenceSubscribedVariables.SelectedItems.Cast<PlcVariableSubscribed>().ToList();

            foreach (PlcVariableSubscribed item in allSelectedPlcVariables)
            {
                PlcVariable normalVariable = new PlcVariable(item.VariableName, item.VariablePath,
                                                            item.NameParentVariable, item.DataTypeName, item.TagTableItem);
                TagTable normalVariableTagTable = AllTagTables.Where(tg => tg.TagTableName == item.TagTableItem.TagTableName).FirstOrDefault();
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
        public void MoveAllSelectedVariablesExecute(object par)
        {
            if (_referenceAllVariables == null)
            {
                VariableConfigurationScreen configurationScreen = par as VariableConfigurationScreen;
                if (configurationScreen is null)
                {
                    return;
                }
                GetReferenceListBoxelements(configurationScreen);
            }

            List<PlcVariable> allSelectedVariables = FindAllSubListBoxes<ListBox>(_referenceAllVariables).
                                                                     SelectMany(listbox => listbox.SelectedItems.OfType<PlcVariable>()).
                                                                     Distinct().
                                                                     ToList();
            foreach (var item in allSelectedVariables)
            {
                PlcVariableSubscribed variableSubscribed = new PlcVariableSubscribed(item);
                SubscripedVariables.Add(variableSubscribed);
            }
        }
        public bool MoveAllSelectedVariablesCanExecute(object par)
        {
            return _referenceAllVariables?.SelectedItems.Count > 0;
        }
        public void SubscribeVariablesExecute(object par)
        {
            List<PlcVariableSubscribed> unsubscribedNotifications = SubscripedVariables.Where(sv => !sv.IsSubscribed).ToList();
            bool? subscriptionResult;

            foreach (PlcVariableSubscribed item in unsubscribedNotifications)
            {
                switch (item.SubscribedValueChangedReaction)
                {
                    case ValueChangedReaction.None:
                        break;
                    case ValueChangedReaction.DatabaseRequest:
                        subscriptionResult = _clientService.SubscribePlcVariable(item, _valueChangedEventHandlerService.ValueChanged_DatabaseRequest);
                        item.IsSubscribed = subscriptionResult.HasValue? subscriptionResult.Value : false;
                        _valueChangedEventHandlerService.AllReadSubscribingVariables.Add(item);
                        break;
                    case ValueChangedReaction.DatabaseWritting:
                        subscriptionResult = _clientService.SubscribePlcVariable(item, _valueChangedEventHandlerService.ValueChanged_DatabaseWritting);
                        item.IsSubscribed = subscriptionResult.HasValue ? subscriptionResult.Value : false;
                        _valueChangedEventHandlerService.AllReadSubscribingVariables.Add(item);
                        break;
                }
            }
        }
        public bool SubscribeVariablesCanExecute(object par)
        {
            return SubscripedVariables.Count > 0;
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
                //TagTable tagTableItem = new TagTable(tagTable.TagTableName);
                AllTagTables.Add(tagTable);
            }
        }
        private IEnumerable<T> FindAllSubListBoxes<T>(DependencyObject parent)
            where T : DependencyObject
        {
            for(int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                DependencyObject childVisualObject = VisualTreeHelper.GetChild(parent, i);

                if(childVisualObject is T matchingChild)
                {
                    yield return matchingChild;
                }

                foreach (T descendant in FindAllSubListBoxes<T>(childVisualObject))
                {
                    yield return descendant;
                }
            }
        }
        #endregion

        #region Interface-Methods

        #endregion
    }
}
