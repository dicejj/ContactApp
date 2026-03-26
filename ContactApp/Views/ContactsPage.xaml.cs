using ContactApp.ViewModels;

namespace ContactApp.Views;

public partial class ContactsPage : ContentPage
{
    public ContactsPage(ContactsViewModel viewModel)
    {
        InitializeComponent();

        // This is the magic line. If it's missing, the page will be blank!
        BindingContext = viewModel;
    }
}