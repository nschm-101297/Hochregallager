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
        private string _nameParentVariable = String.Empty;
        [Category("Variable")]
        [DisplayName("Parent variable")]
        [ReadOnly(true)]
        public string NameParentVariable
        {
            get { return _nameParentVariable; }
            private set
            {
                _nameParentVariable = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(NameParentVariable)));
            }
        }
        private string _dataTypeName;
        [Category("Variable")]
        [DisplayName("Data type")]
        [ReadOnly(true)]
        public string DataTypeName
        {
            get { return _dataTypeName; }
            set
            {
                _dataTypeName = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(DataTypeName)));
            }
        }

        private TagTable _tagTableItem;

        public TagTable TagTableItem
        {
            get { return _tagTableItem; }
            private set 
            { 
                _tagTableItem = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(TagTableItem)));
            }
        }

        #endregion

        #region Events
        public event PropertyChangedEventHandler PropertyChanged;
        #endregion

        #region Constructors
        public PlcVariable(string variableName, string variablePath, string nameVariableList, string dataTypeName, TagTable parentPlcVariable)
        {
            VariableName = variableName;
            VariablePath = variablePath;
            NameParentVariable = nameVariableList;
            DataTypeName = dataTypeName;
            TagTableItem = parentPlcVariable;
        }
        public PlcVariable(PlcVariable variable)
        {
            VariableName = variable.VariableName;
            VariablePath = variable.VariablePath;
            NameParentVariable = variable.NameParentVariable;
            DataTypeName = variable.DataTypeName;
            TagTableItem = variable.TagTableItem;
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
