using lab_11.Models;
using lab_11.Services;

namespace lab_11.ViewModels
{
    public class ContactEditViewModel : ObservableObject, INavigationAware
    {
        private readonly INavigationService _navigation;

        private Contact? _contact;
        private string _editName = string.Empty;
        private string _editPhone = string.Empty;
        private string _editEmail = string.Empty;

        public string EditName
        {
            get => _editName;
            set
            {
                _editName = value;
                OnPropertyChanged();
                SaveCommand.RaiseCanExecuteChanged();
            }
        }

        public string EditPhone
        {
            get => _editPhone;
            set
            {
                _editPhone = value;
                OnPropertyChanged();
                SaveCommand.RaiseCanExecuteChanged();
            }
        }

        public string EditEmail
        {
            get => _editEmail;
            set
            {
                _editEmail = value;
                OnPropertyChanged();
            }
        }

        public RelayCommand SaveCommand { get; }

        public RelayCommand CancelCommand { get; }

        public ContactEditViewModel(INavigationService navigation)
        {
            _navigation = navigation;

            SaveCommand = new RelayCommand(Save, CanSave);
            CancelCommand = new RelayCommand(Cancel);
        }

        public void OnNavigatedTo(object? parameter)
        {
            if (parameter is Contact contact)
            {
                _contact = contact;

                EditName = contact.Name;
                EditPhone = contact.Phone;
                EditEmail = contact.Email;
            }
        }

        private bool CanSave()
        {
            return _contact != null
                   && !string.IsNullOrWhiteSpace(EditName)
                   && !string.IsNullOrWhiteSpace(EditPhone);
        }

        private void Save()
        {
            if (_contact == null)
            {
                return;
            }

            _contact.Name = EditName.Trim();
            _contact.Phone = EditPhone.Trim();
            _contact.Email = EditEmail.Trim();

            _navigation.NavigateTo<ContactsListViewModel>();
        }

        private void Cancel()
        {
            _navigation.NavigateTo<ContactsListViewModel>();
        }
    }
}
