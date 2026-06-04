using System.Collections.ObjectModel;
using lab_11.Models;
using lab_11.Services;

namespace lab_11.ViewModels
{
    public class ContactsListViewModel : ObservableObject
    {
        private readonly INavigationService _navigation;
        private readonly IContactRepository _repository;

        private Contact? _selectedContact;
        private string _newName = string.Empty;
        private string _newPhone = string.Empty;
        private string _newEmail = string.Empty;

        public ObservableCollection<Contact> Contacts => _repository.Contacts;

        public Contact? SelectedContact
        {
            get => _selectedContact;
            set
            {
                _selectedContact = value;
                OnPropertyChanged();

                EditContactCommand.RaiseCanExecuteChanged();
                DeleteContactCommand.RaiseCanExecuteChanged();
            }
        }

        public string NewName
        {
            get => _newName;
            set
            {
                _newName = value;
                OnPropertyChanged();
                AddContactCommand.RaiseCanExecuteChanged();
            }
        }

        public string NewPhone
        {
            get => _newPhone;
            set
            {
                _newPhone = value;
                OnPropertyChanged();
                AddContactCommand.RaiseCanExecuteChanged();
            }
        }

        public string NewEmail
        {
            get => _newEmail;
            set
            {
                _newEmail = value;
                OnPropertyChanged();
            }
        }

        public RelayCommand AddContactCommand { get; }

        public RelayCommand EditContactCommand { get; }

        public RelayCommand DeleteContactCommand { get; }

        public ContactsListViewModel(
            INavigationService navigation,
            IContactRepository repository)
        {
            _navigation = navigation;
            _repository = repository;

            AddContactCommand = new RelayCommand(AddContact, CanAddContact);
            EditContactCommand = new RelayCommand(EditContact, CanEditContact);
            DeleteContactCommand = new RelayCommand(DeleteContact, CanDeleteContact);
        }

        private bool CanAddContact()
        {
            return !string.IsNullOrWhiteSpace(NewName)
                   && !string.IsNullOrWhiteSpace(NewPhone);
        }

        private void AddContact()
        {
            var contact = new Contact
            {
                Name = NewName.Trim(),
                Phone = NewPhone.Trim(),
                Email = NewEmail.Trim()
            };

            _repository.Add(contact);

            NewName = string.Empty;
            NewPhone = string.Empty;
            NewEmail = string.Empty;
        }

        private bool CanEditContact()
        {
            return SelectedContact != null;
        }

        private void EditContact()
        {
            if (SelectedContact == null)
            {
                return;
            }

            _navigation.NavigateTo<ContactEditViewModel>(SelectedContact);
        }

        private bool CanDeleteContact()
        {
            return SelectedContact != null;
        }

        private void DeleteContact()
        {
            if (SelectedContact == null)
            {
                return;
            }

            _repository.Remove(SelectedContact);
            SelectedContact = null;
        }
    }
}
