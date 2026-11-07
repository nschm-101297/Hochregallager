using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagementSystem.Models.PLC
{
    public class TagTableView : INotifyPropertyChanged
    {
        #region Properties
        private TagTable _tagTablePlcProject;

        public TagTable TagTablePlcProject
        {
            get { return _tagTablePlcProject; }
            set
            {
                _tagTablePlcProject = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(TagTablePlcProject)));
            }
        }
        private ObservableCollection<PlcVariableView> _tagTableVariablesView;

        public ObservableCollection<PlcVariableView> TagTableVariablesView
        {
            get { return _tagTableVariablesView; }
            set
            {
                _tagTableVariablesView = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(TagTableVariablesView)));
            }
        }

        #endregion

        #region Events
        public event PropertyChangedEventHandler PropertyChanged;
        #endregion

        #region Constructors
        public TagTableView() { }
        public TagTableView(TagTable tagTable)
        {
            TagTablePlcProject = tagTable;
            TagTableVariablesView = new ObservableCollection<PlcVariableView>();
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
