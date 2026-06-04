using System.Collections.ObjectModel;
using lab_11.Models;

namespace lab_11.Services
{
    public interface IContactRepository
    {
        ObservableCollection<Contact> Contacts { get; }

        void Add(Contact contact);

        void Remove(Contact contact);
    }
}
