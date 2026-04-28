using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TransLogisticIS.Services
{
    /// <summary>
    /// Интерфейс для получения пароля из элемента PasswordBox
    /// (необходим из-за того, что PasswordBox не поддерживает привязку)
    /// </summary>
    public interface IGettingPassword
    {
        string GetPassword();
    }
}