using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using WarehouseManagementSystem.Models.PLC;

namespace WarehouseManagementSystem.Services.FileHandling
{
    public class SaveSubscribedVariablesToFileService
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
            if (!Path.Exists(path))
            {
                return false;
            }
            ObservableCollection<PlcVariableSubscribed> onlyAlreadySubscribesVariables = new ObservableCollection<PlcVariableSubscribed>(subscribedVariables.Where(sv => sv.IsSubscribed).ToList());
            FileStream saveFileStream = new FileStream(path, FileMode.Create);

            try
            {
                if (onlyAlreadySubscribesVariables is null || onlyAlreadySubscribesVariables?.Count == 0)
                {
                    await JsonSerializer.SerializeAsync(saveFileStream, new ObservableCollection<PlcVariableSubscribed>());
                    Debug.WriteLine($"Beschreibbar: {saveFileStream.CanWrite}");
                    Debug.WriteLine($"Länge: {saveFileStream.Length}");
                    Debug.WriteLine($"Position: {saveFileStream.Position}");
                    Debug.WriteLine(saveFileStream.Name);
                    saveFileStream.Close();
                    return true;
                }
                else
                {
                    await JsonSerializer.SerializeAsync(saveFileStream, onlyAlreadySubscribesVariables);
                    saveFileStream.Close();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                                "Saving subscribed variables",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
                saveFileStream.Close(); 
                return false;
            }

        }

        public async Task<ObservableCollection<PlcVariableSubscribed>?> ReadAllSubscribedVariables(string path)
        {
            string fileExtension = Path.GetExtension(path);
            if (fileExtension.Length == 0)
            {
                return null;
            }
            if (!Path.Exists(path))
            {
                return null;
            }

            try
            {
                string json = File.ReadAllText(path);

                ObservableCollection<PlcVariableSubscribed>? variables =
                    JsonSerializer.Deserialize<ObservableCollection<PlcVariableSubscribed>>(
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
                                "Reading subscribed variables",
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
