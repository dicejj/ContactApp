using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactApp.Models;
using ContactApp.Views;
using System.Xml.Linq;

namespace ContactApp.ViewModels;

public partial class AddContactViewModel : ObservableObject
{
    private readonly ContactsViewModel _contactsViewModel;

    [ObservableProperty] private string name;
    [ObservableProperty] private string email;
    [ObservableProperty] private string phoneNumber;
    [ObservableProperty] private string description;

    public AddContactViewModel(ContactsViewModel contactsViewModel)
    {
        _contactsViewModel = contactsViewModel;
    }

    [RelayCommand]
    async Task Save()
    {
        if (string.IsNullOrWhiteSpace(Name)) return;

        var newContact = new ContactApp.Models.Contact
        {
            Name = Name,
            Email = Email,
            PhoneNumber = PhoneNumber,
            Description = Description
        };

        _contactsViewModel.Contacts.Add(newContact);

        // Clear fields
        Name = Email = PhoneNumber = Description = string.Empty;

        // Navigate to Contacts Page
        await Shell.Current.GoToAsync(nameof(ContactsPage));
    }
}