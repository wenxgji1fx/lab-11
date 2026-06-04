using System.Collections.ObjectModel;
using lab_11.Models;

namespace lab_11.Services
{
    public class ContactRepository : IContactRepository
    {
        public ObservableCollection<Contact> Contacts { get; }

        public ContactRepository()
        {
            Contacts = new ObservableCollection<Contact>
            {
                new Contact
                {
                    Name = "Ivan Ivanov",
                    Phone = "+7 900 111-22-33",
                    Email = "ivan@example.com"
                },
                new Contact
                {
                    Name = "Petr Petrov",
                    Phone = "+7 900 444-55-66",
                    Email = "petr@example.com"
                },
                new Contact
                {
                    Name = "Anna Smirnova",
                    Phone = "+7 900 777-88-99",
                    Email = "anna@example.com"
                }
            };
        }

        public void Add(Contact contact)
        {
            Contacts.Add(contact);
        }

        public void Remove(Contact contact)
        {
            Contacts.Remove(contact);
        }
    }
}
