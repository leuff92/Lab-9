using Lab_9.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Lab_9.ViewModels
{
    // ViewModel: связывает View и Model, хранит команды и данные для интерфейса
    public class MainViewModel : ObservableObject
    {
        public ObservableCollection<Contact> Contacts { get; }

        private string _name = string.Empty;
        public string Name
        {
            get => _name;
            set => Set(ref _name, value);
        }

        private string _phone = string.Empty;
        public string Phone
        {
            get => _phone;
            set => Set(ref _phone, value);
        }

        private Contact? _selectedContact;
        public Contact? SelectedContact
        {
            get => _selectedContact;
            set => Set(ref _selectedContact, value);
        }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }

        public MainViewModel()
        {
            Contacts = new ObservableCollection<Contact>();

            AddCommand = new RelayCommand(AddContact, CanAddContact);
            DeleteCommand = new RelayCommand<Contact>(DeleteContact, CanDeleteContact);
        }

        private void AddContact()
        {
            var contact = new Contact(Name, Phone);
            Contacts.Add(contact);

            Name = string.Empty;
            Phone = string.Empty;
        }

        private bool CanAddContact()
        {
            return !string.IsNullOrWhiteSpace(Name)
                   && Regex.IsMatch(Phone, @"^(\+7\d{10}|\d{10})$");
        }

        private void DeleteContact(object? parameter)
        {
            if (parameter is Contact contact)
                Contacts.Remove(contact);
        }

        private bool CanDeleteContact(object? parameter)
        {
            return parameter is Contact;
        }
    }
}
