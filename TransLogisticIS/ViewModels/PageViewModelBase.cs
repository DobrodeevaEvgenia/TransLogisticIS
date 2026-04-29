using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TransLogisticIS.ViewModels
{
    /// <summary>
    /// Базовый класс для ViewModel всех страниц
    /// </summary>
    public abstract class PageViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        /// <summary>
        /// Заголовок страницы (отображается в браузере и в меню)
        /// </summary>
        public abstract string Title { get; }
    }
}