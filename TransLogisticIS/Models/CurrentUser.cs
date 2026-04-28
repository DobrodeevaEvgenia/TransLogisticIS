using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TransLogisticIS.Models
{
    /// <summary>
    /// Модель текущего авторизованного пользователя
    /// </summary>
    public class CurrentUser
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Patronymic { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string UserType { get; set; }
        public int UserTypeId { get; set; }

        public string FullName => $"{LastName} {FirstName} {Patronymic}".Trim();
        public string ShortName => $"{LastName} {FirstName?[0]}".Trim() + (Patronymic != null ? $".{Patronymic[0]}." : "");
    }
}