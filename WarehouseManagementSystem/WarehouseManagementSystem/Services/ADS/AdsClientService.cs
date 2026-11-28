using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using TwinCAT;
using TwinCAT.Ads;
using TwinCAT.Ads.TypeSystem;
using TwinCAT.TypeSystem;
using WarehouseManagementSystem.Models.ADS;
using WarehouseManagementSystem.Models.PLC;

namespace WarehouseManagementSystem.Services.ADS
{
    public sealed class AdsClientService : INotifyPropertyChanged, IDisposable
    {
        #region Properties
        private bool _disposed;
        private string _amsNetId;
        private string _portNumber;
        private AdsClient _adsClient;
        private List<Symbol> _allSubscribedVariables;
        #endregion

        #region Events
        public event PropertyChangedEventHandler PropertyChanged;
        public EventHandler<ConnectionStateChangedEventArgs>? ConnectionStateChanged;
        #endregion

        #region Constructors
        public AdsClientService()
        {
            _adsClient = new AdsClient();
            _adsClient.ConnectionStateChanged += RuntimeClient_ConnectionStateChanged;
            _allSubscribedVariables = new List<Symbol>();
        }
        #endregion

        #region Command-Methods

        #endregion

        #region Methods
        public void ClientConnect(string amsNetId, int portNumber)
        {
            _amsNetId = amsNetId;
            _portNumber = portNumber.ToString();
            AmsNetId netId = new AmsNetId(amsNetId);
            _adsClient.Connect(netId, portNumber);
        }
        public void ClientDisconnect()
        {
            _adsClient.Disconnect();
        }
        public async Task<AdsClientConnection> GetAdsConnection()
        {
            AdsClientConnection adsConncetionClient = new AdsClientConnection();

            adsConncetionClient.AmsNetID.CurrentValue = _adsClient.Address.ToString();
            var clientState = await _adsClient.ReadStateAsync(CancellationToken.None);
            if (clientState.Succeeded)
            {
                adsConncetionClient.AdsState.CurrentValue = clientState.State.AdsState.ToString();
                adsConncetionClient.DeviceState.CurrentValue = clientState.State.DeviceState.ToString();
            }
            adsConncetionClient.ChannelPortType.CurrentValue = _adsClient.ChannelPortType.ToString();
            adsConncetionClient.ChannelProtocol.CurrentValue = _adsClient.ChannelProtocol.ToString();
            adsConncetionClient.SourceAddress.CurrentValue = _adsClient.SourceAddress.ToString();
            adsConncetionClient.ConnectionTimeout.CurrentValue = _adsClient.Timeout.ToString();
            adsConncetionClient.ClientIsConnected.CurrentValue = _adsClient.IsConnected.ToString();
            adsConncetionClient.ClientIsDisposed.CurrentValue = _adsClient.IsDisposed.ToString();
            adsConncetionClient.ClientIsLocal.CurrentValue = _adsClient.IsLocal.ToString();

            return adsConncetionClient;
        }
        public async Task<ObservableCollection<TagTable>?> GetAllPlcVariables()
        {
            if (!_adsClient.IsConnected)
            {
                return null;
            }

            CancellationToken cancel = CancellationToken.None;
            ISymbolLoader loader = SymbolLoaderFactory.Create(_adsClient, SymbolLoaderSettings.Default);
            ResultSymbols allSymbols = await loader.GetSymbolsAsync(cancel);
            ObservableCollection<TagTable> allTagTables = new ObservableCollection<TagTable>();

            foreach(ISymbol tagTable in allSymbols.Symbols)
            {
                TagTable itemTagTable = new TagTable(tagTable.InstanceName);
                foreach(ISymbol plcVariable in tagTable.SubSymbols)
                {
                    PlcVariable itemPlcVariable = new PlcVariable(plcVariable.InstanceName, plcVariable.InstancePath, plcVariable.Parent.InstanceName, plcVariable.DataType.Name,
                        itemTagTable);
                    itemTagTable.SubVariables.Add(itemPlcVariable);
                    GetSubSymbolsPlcVariable(plcVariable, itemPlcVariable, itemTagTable);
                }
                allTagTables.Add(itemTagTable);
            }
            return allTagTables;
        }
        private void GetSubSymbolsPlcVariable(ISymbol parentSymbol, PlcVariable parentPlcVariable, TagTable tagTable)
        {
            foreach (ISymbol plcVariable in parentSymbol.SubSymbols)
            {
                PlcVariable itemPlcVariable = new PlcVariable(plcVariable.InstanceName, plcVariable.InstancePath, plcVariable.Parent.InstanceName, plcVariable.DataType.Name, tagTable);
                tagTable.SubVariables.Add(itemPlcVariable);
                GetSubSymbolsPlcVariable(plcVariable, itemPlcVariable, tagTable);
            }
        }
        public bool? SubscribePlcVariable(PlcVariableSubscribed variableSubscribed, EventHandler<ValueChangedEventArgs> valueChangedEventhandler)
        {
            if (!_adsClient.IsConnected)
            {
                return null;
            }

            Symbol existingSymbol = _allSubscribedVariables.Where(sv => sv.InstancePath == variableSubscribed.VariablePath).FirstOrDefault();
            if (existingSymbol != null)
            {
                return false;
            }

            try
            {
                ISymbolLoader loader = SymbolLoaderFactory.Create(_adsClient, SymbolLoaderSettings.Default);
                Symbol subscribingSymbol = (Symbol)loader.Symbols[variableSubscribed.VariablePath];
                subscribingSymbol.NotificationSettings = new NotificationSettings(AdsTransMode.OnChange, 500, 0);
                subscribingSymbol.ValueChanged += valueChangedEventhandler;
                _allSubscribedVariables.Add(subscribingSymbol);
                return true;
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message,
                                "Variable Subscribing",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
                return false;
            }
        }
        public bool? DesubscribePlcVariable(PlcVariableSubscribed variableSubscribed, EventHandler<ValueChangedEventArgs> valueChangedEventhandler)
        {
            if (!_adsClient.IsConnected)
            {
                return null;
            }

            try
            {
                Symbol subscribingSymbol = _allSubscribedVariables.Where(sv => sv.InstancePath == variableSubscribed.VariablePath).FirstOrDefault();
                if (subscribingSymbol == null)
                {
                    return null;
                }
                subscribingSymbol.ValueChanged -= valueChangedEventhandler;
                _allSubscribedVariables.Remove(subscribingSymbol);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                                "Variable Desubscribing",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
                return false;
            }
        }
        #endregion

        #region Interface-Methods
        public void Dispose()
        {
            if(_disposed) return;

            _adsClient.ConnectionStateChanged -= RuntimeClient_ConnectionStateChanged;
            ClientDisconnect();
            _adsClient.Dispose();

            _disposed = true;
        }
        #endregion

        #region Eventhandler
        private void RuntimeClient_ConnectionStateChanged(object? sender, ConnectionStateChangedEventArgs e)
        {
            ConnectionStateChanged?.Invoke(this, e);
        }
        #endregion
    }
}
