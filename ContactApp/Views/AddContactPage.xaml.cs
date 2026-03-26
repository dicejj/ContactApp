using ContactApp.ViewModels;

namespace ContactApp.Views;

public partial class AddContactPage : ContentPage
{
    public AddContactPage(AddContactViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel; // This is the magic line that makes the buttons work
    }
}