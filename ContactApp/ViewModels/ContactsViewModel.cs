using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
// Add this alias:
using ContactModel = ContactApp.Models.Contact;
using ContactApp.Views;

namespace ContactApp.ViewModels;

public partial class ContactsViewModel : ObservableObject
{
    // Use the alias here
    public ObservableCollection<ContactApp.Models.Contact> Contacts { get; } = new();
    [RelayCommand]
    // Use the alias here
    async Task GoToDetails(ContactApp.Models.Contact contact)
    {
        if (contact == null) return;

        await Shell.Current.GoToAsync(nameof(ContactDetailsPage), new Dictionary<string, object>
        {
            { "SelectedContact", contact }
        });
    }

    [RelayCommand]
    async Task GoToAddContact()
    {
        await Shell.Current.GoToAsync("..");
    }
}