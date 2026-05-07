using Lab_9.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Lab_9.Models
{
    // Model: хранит данные одного контакта
    public class Contact : ObservableObject
    {
        private string _name = string.Empty;
        private string _phone = string.Empty;

        public Contact(string name, string phone)
        {
            Name = name;
            Phone = phone;

            if (!Validate())
                throw new ArgumentException("Некорректные данные контакта");
        }

        public string Name
        {
            get => _name;
            set => Set(ref _name, value);
        }

        public string Phone
        {
            get => _phone;
            set => Set(ref _phone, value);
        }

        // Проверка: имя не пустое, телефон +7XXXXXXXXXX или XXXXXXXXXX
        public bool Validate()
        {
            if (string.IsNullOrWhiteSpace(Name))
                return false;

            return Regex.IsMatch(Phone, @"^(\+7\d{10}|\d{10})$");
        }
    }
}
