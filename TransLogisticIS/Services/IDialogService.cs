using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TransLogisticIS.Services
{
   /// Типы диалоговых окон
    public enum DialogType
    {
        Info,      // Информационное окно
        Error,     // Окно ошибки
        Question   // Окно с вопросом (Да/Нет)
    }
    /// Результат диалогового окна
    public enum DialogResult
    {
        Ok,         // Нажата кнопка ОК
        Yes,        // Нажата кнопка Да
        No          // Нажата кнопка Нет
    }
    /// Интерфейс сервиса диалоговых окон
    public interface IDialogService
    {
        DialogResult ShowDialog(string message, string title, DialogType type);
    }
}