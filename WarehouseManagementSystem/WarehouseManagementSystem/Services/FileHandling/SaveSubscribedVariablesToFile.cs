using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using WarehouseManagementSystem.Models.PLC;

namespace WarehouseManagementSystem.Services.FileHandling
{
    public class SaveSubscribedVariablesToFile
    {
        #region Properties

        #endregion

        #region Events
        
        #endregion

        #region Constructors

        #endregion

        #region Command-Methods

        #endregion

        #region Methods
        public async Task<bool> WriteAllSubscribedVariables(ObservableCollection<PlcVariableSubscribed> subscribedVariables, string path)
        {
            string fileExtension = Path.GetExtension(path);
            if (fileExtension.Length == 0)
            {
                return false;
            }
            ObservableCollection<PlcVariableSubscribed> onlyAlreadySubscribesVariables = new ObservableCollection<PlcVariableSubscribed>(subscribedVariables.Where(sv => sv.IsSubscribed).ToList());

            try
            {
                FileStream saveFileStream = new FileStream(path, FileMode.Create);
                await JsonSerializer.SerializeAsync(saveFileStream, onlyAlreadySubscribesVariables);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                                "Saving subscribed variables",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
                return false;
            }

        }

        public async Task<List<PlcVariableSubscribed>?> ReadAllSubscribedVariables(string path)
        {
            string fileExtension = Path.GetExtension(path);
            if (fileExtension.Length == 0)
            {
                return null;
            }

            try
            {
                string json = File.ReadAllText(path);

                List<PlcVariableSubscribed>? variables =
                    JsonSerializer.Deserialize<List<PlcVariableSubscribed>>(
                        json,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                return variables;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                                "Saving subscribed variables",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
                return null;
            }

        }
        #endregion

        #region Interface-Methods

        #endregion
    }
}
