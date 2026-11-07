using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagementSystem.Models.PLC
{
    public class PlcVariableView : INotifyPropertyChanged
    {
        #region Properties
        private bool _isMarkedForSubscription;
        [Browsable(false)]
        public bool IsMarkedForSubscription
        {
            get { return _isMarkedForSubscription; }
            set
            {
                _isMarkedForSubscription = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsMarkedForSubscription)));
                if (SubVariablesView != null)
                {
                    SelectAllSubVariables();
                }
            }
        }
        private PlcVariable _plcVariablePlcProject;

        public PlcVariable PlcVariablePlcProject
        {
            get { return _plcVariablePlcProject; }
            set { _plcVariablePlcProject = value; }
        }
        private ObservableCollection<PlcVariableView> _subVariablesView;
        [Browsable(false)]
        public ObservableCollection<PlcVariableView> SubVariablesView
        {
            get { return _subVariablesView; }
            set
            {
                _subVariablesView = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SubVariablesView)));
            }
        }

        #endregion

        #region Events
        public event PropertyChangedEventHandler PropertyChanged;
        #endregion

        #region Constructors
        public PlcVariableView() 
        {
            SubVariablesView = new ObservableCollection<PlcVariableView>();
        }
        public PlcVariableView(PlcVariable plcVariable)
        {
            IsMarkedForSubscription = false;
            PlcVariablePlcProject = plcVariable;
            SubVariablesView = new ObservableCollection<PlcVariableView>();
        }
        #endregion

        #region Command-Methods

        #endregion

        #region Methods
        private void SelectAllSubVariables()
        {
            foreach (PlcVariableView plcVariableItem in SubVariablesView)
            {
                plcVariableItem.IsMarkedForSubscription = IsMarkedForSubscription;
            }
        }
        #endregion

        #region Interface-Methods

        #endregion
    }
}
