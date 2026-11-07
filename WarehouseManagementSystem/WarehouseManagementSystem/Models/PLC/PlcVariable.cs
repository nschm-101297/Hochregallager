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
    public class PlcVariable : INotifyPropertyChanged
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
        private string _nameVariableList = String.Empty;
        [Category("Variable")]
        [DisplayName("Variable list")]
        [ReadOnly(true)]
        public string NameVariableList
        {
            get { return _nameVariableList; }
            private set
            {
                _nameVariableList = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(NameVariableList)));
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
        public PlcVariable(string variableName, string variablePath, string nameVariableList)
        {
            VariableName = variableName;
            VariablePath = variablePath;
            NameVariableList = nameVariableList;
            SubVariables = new ObservableCollection<PlcVariable>();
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
