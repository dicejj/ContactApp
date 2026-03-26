using ContactApp.ViewModels;

namespace ContactApp.Views;

public partial class ContactDetailsPage : ContentPage
{
    public ContactDetailsPage(ContactDetailsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}