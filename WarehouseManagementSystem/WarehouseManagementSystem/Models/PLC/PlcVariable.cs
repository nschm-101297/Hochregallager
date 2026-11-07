using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwinCAT.Ads.TypeSystem;

namespace WarehouseManagementSystem.Models.PLC
{
    public class PlcVariable : INotifyPropertyChanged, IParentPlcVariable
    {
        #region Properties
        private string _variableName = String.Empty;
        [Category("Variable")]
        [DisplayName("Variable name")]
        [ReadOnly(true)]
        public string VariableName
        {
            get { return _variableName; }
            private set
            {
                _variableName = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(VariableName)));
            }
        }
        private string _variablePath = String.Empty;
        [Category("Variable")]
        [DisplayName("Full name")]
        [ReadOnly(true)]
        public string VariablePath
        {
            get { return _variablePath; }
            private set
            {
                _variablePath = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(VariablePath)));
            }
        }
        private IParentPlcVariable _parentPlcVariable;
        [Browsable(false)]
        public IParentPlcVariable ParentPlcVariable
        {
            get { return _parentPlcVariable; }
            private set 
            { 
                _parentPlcVariable = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ParentPlcVariable)));
            }
        }

        private ObservableCollection<PlcVariable> _subVariables;

        public ObservableCollection<PlcVariable> SubVariables
        {
            get { return _subVariables; }
            private set
            {
                _subVariables = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SubVariables)));
            }
        }

        #endregion

        #region Events
        public event PropertyChangedEventHandler PropertyChanged;
        #endregion

        #region Constructors
        public PlcVariable(string variableName, string variablePath)
        {
            VariableName = variableName;
            VariablePath = variablePath;
            SubVariables = new ObservableCollection<PlcVariable>();
            ParentPlcVariable = null;
        }
        public PlcVariable(string variableName, string variablePath, IParentPlcVariable parentPlcVariable)
        {
            VariableName = variableName;
            VariablePath = variablePath;
            SubVariables = new ObservableCollection<PlcVariable>();
            ParentPlcVariable = parentPlcVariable;
        }
        #endregion

        #region Command-Methods

        #endregion

        #region Methods

        #endregion

        #region Interface-Methods

        #endregion
    }
}
