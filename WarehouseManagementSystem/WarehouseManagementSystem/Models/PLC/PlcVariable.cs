using System;
using System.Collections.Generic;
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
        private string _dataTypeName = typeof(T).Name;
        [Category("Variable")]
        [DisplayName("Data type")]
        [ReadOnly(true)]
        public string DataTypeName
        {
            get { return _dataTypeName; }
            private set 
            { 
                _dataTypeName = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(DataTypeName)));
            }
        }

        private Symbol _adsVariableReference;
        [Browsable(false)]
        public Symbol AdsVariableReference
        {
            get { return _adsVariableReference; }
            private set 
            { 
                _adsVariableReference = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AdsVariableReference)));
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
