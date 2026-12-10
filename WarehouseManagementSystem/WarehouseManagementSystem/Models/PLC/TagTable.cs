using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagementSystem.Models.PLC
{
    public class TagTable : INotifyPropertyChanged, IParentPlcVariable
    {
        #region Properties
        private string _tagTableName = String.Empty;
        public string TagTableName
        {
            get { return _tagTableName; }
            private set
            {
                _tagTableName = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(TagTableName)));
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
        public TagTable(string tagTableName)
        {
            TagTableName = tagTableName;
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
