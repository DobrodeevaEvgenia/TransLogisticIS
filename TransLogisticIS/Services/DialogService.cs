using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace TransLogisticIS.Services
{
    /// <summary>
    /// Реализация сервиса диалоговых окон с использованием стандартного MessageBox
    /// </summary>
    public class DialogService : IDialogService
    {
        public DialogResult ShowDialog(string message, string title, DialogType type)
        {
            MessageBoxButton button;
            MessageBoxImage icon;
            MessageBoxResult result;

            // Настройка кнопок и иконки в зависимости от типа
            switch (type)
            {
                case DialogType.Question:
                    button = MessageBoxButton.YesNo;
                    icon = MessageBoxImage.Question;
                    result = MessageBox.Show(message, title, button, icon);
                    return result == MessageBoxResult.Yes ? DialogResult.Yes : DialogResult.No;

                case DialogType.Error:
                    button = MessageBoxButton.OK;
                    icon = MessageBoxImage.Error;
                    MessageBox.Show(message, title, button, icon);
                    return DialogResult.Ok;

                case DialogType.Info:
                default:
                    button = MessageBoxButton.OK;
                    icon = MessageBoxImage.Information;
                    MessageBox.Show(message, title, button, icon);
                    return DialogResult.Ok;
            }
        }
    }
}