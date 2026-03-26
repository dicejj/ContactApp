using ContactApp.Views;

namespace ContactApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Register the routes so the app knows how to navigate to these pages
        Routing.RegisterRoute(nameof(ContactsPage), typeof(ContactsPage));
        Routing.RegisterRoute(nameof(ContactDetailsPage), typeof(ContactDetailsPage));
    }
}