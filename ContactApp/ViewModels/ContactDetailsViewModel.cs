using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ContactApp.ViewModels;

[QueryProperty(nameof(Contact), "SelectedContact")]
public partial class ContactDetailsViewModel : ObservableObject
{
    [ObservableProperty]
    private ContactApp.Models.Contact contact;

    [ObservableProperty]
    private bool isEditing;

    [ObservableProperty]
    private bool isNotEditing = true;

    [RelayCommand]
    void ToggleEdit()
    {
        IsEditing = !IsEditing;
        IsNotEditing = !IsEditing;
    }

    [RelayCommand]
    async Task Save()
    {
        ToggleEdit();
    }

    [RelayCommand]
    async Task GoBack()
    {
        await Shell.Current.GoToAsync("..");
    }
}