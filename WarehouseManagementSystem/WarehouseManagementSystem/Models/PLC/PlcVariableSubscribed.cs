using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagementSystem.Models.PLC
{
    public class PlcVariableSubscribed : PlcVariable, INotifyPropertyChanged
    {
        #region Properties
        private bool _isSubscribed;
        [Category("Variable subscription")]
        [DisplayName("Subscription")]
        [ReadOnly(true)]
        public bool IsSubscribed
        {
            get { return _isSubscribed; }
            set 
            { 
                _isSubscribed = value; 
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsSubscribed)));
            }
        }
        private ValueChangedReaction _subscribedValueChangedReaction;
        [Category("Variable subscription")]
        [DisplayName("Value changed reaction")]
        [ReadOnly(false)]
        public ValueChangedReaction SubscribedValueChangedReaction
        {
            get { return _subscribedValueChangedReaction; }
            set 
            { 
                _subscribedValueChangedReaction = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SubscribedValueChangedReaction)));
            }
        }

        #endregion

        #region Events
        public event PropertyChangedEventHandler PropertyChanged;
        #endregion

        #region Constructors
        public PlcVariableSubscribed(PlcVariable toSubscribingVariable) :
            base(toSubscribingVariable)
        {
            IsSubscribed = false;
            SubscribedValueChangedReaction = ValueChangedReaction.None;
        }
        public PlcVariableSubscribed(PlcVariable toSubscribingVariable, bool isSubsribed) :
            base(toSubscribingVariable)
        {
            IsSubscribed = isSubsribed;
            SubscribedValueChangedReaction = ValueChangedReaction.None;
        }
        public PlcVariableSubscribed(PlcVariable toSubscribingVariable, bool isSubsribed, ValueChangedReaction changedReaction) :
            base(toSubscribingVariable)
        {
            IsSubscribed = isSubsribed;
            SubscribedValueChangedReaction = changedReaction;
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
