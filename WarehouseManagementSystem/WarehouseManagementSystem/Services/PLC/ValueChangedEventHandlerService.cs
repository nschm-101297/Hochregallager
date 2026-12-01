using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwinCAT.TypeSystem;
using WarehouseManagementSystem.Models.PLC;
using WarehouseManagementSystem.Services.Database;

namespace WarehouseManagementSystem.Services.PLC
{
    public class ValueChangedEventHandlerService : INotifyPropertyChanged
    {
        #region Properties
        private DatabaseService _databaseServiceInstance;
        private ObservableCollection<PlcVariableSubscribed> _allReadSubscribingVariables;
        public ObservableCollection<PlcVariableSubscribed> AllReadSubscribingVariables 
        {
            get {  return _allReadSubscribingVariables; } 
            private set
            {
                _allReadSubscribingVariables = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AllReadSubscribingVariables)));
            } 
        }
        #endregion

        #region Events
        public event PropertyChangedEventHandler PropertyChanged;
        #endregion

        #region Constructors
        public ValueChangedEventHandlerService(ObservableCollection<PlcVariableSubscribed> allReadSubscribingVariables, DatabaseService databaseService)
        {
            _databaseServiceInstance = databaseService;
            AllReadSubscribingVariables = new ObservableCollection<PlcVariableSubscribed>();
            LoadAllSubscribedServices(allReadSubscribingVariables);
        }
        #endregion

        #region Command-Methods

        #endregion

        #region Methods
        private void LoadAllSubscribedServices(ObservableCollection<PlcVariableSubscribed> allSubscribedServices)
        {
            foreach (PlcVariableSubscribed item in allSubscribedServices)
            {
                AllReadSubscribingVariables.Add(item);
            }
        }
        public void ValueChanged_DatabaseRequest(object sender, ValueChangedEventArgs e)
        {

        }
        public void ValueChanged_DatabaseWritting(object sender, ValueChangedEventArgs e)
        {

        }
        #endregion

        #region Interface-Methods

        #endregion
    }
}
