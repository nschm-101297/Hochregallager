using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagementSystem.Models.PLC
{
    public class TagTable : INotifyPropertyChanged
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
        public TagTable() { }
        public TagTable(string variableName)
        {
            VariableName = variableName;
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
