using System.Windows;using Hospital.Admin.Desktop.ViewModels;using Hospital.Admin.Desktop.Views;
namespace Hospital.Admin.Desktop.Services;
public sealed class NavigationService(IServiceProvider services,TokenStore tokens,SessionEvents events)
{
    private Window? _current;
    public void ShowLogin(){Application.Current.Dispatcher.Invoke(()=>{tokens.Clear();Swap(services.GetRequiredService<LoginWindow>());});}
    public void ShowMain(){Application.Current.Dispatcher.Invoke(()=>Swap(services.GetRequiredService<MainWindow>()));}
    private void Swap(Window next){var previous=_current;_current=next;if(!next.IsVisible)next.Show();previous?.Close();}
    public void Initialize(){events.Unauthorized+=(_,_)=>ShowLogin();}
}
