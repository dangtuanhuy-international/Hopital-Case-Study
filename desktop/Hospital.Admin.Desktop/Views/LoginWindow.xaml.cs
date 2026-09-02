using System.Windows;using System.Windows.Controls;using Hospital.Admin.Desktop.ViewModels;
namespace Hospital.Admin.Desktop.Views;public partial class LoginWindow:Window{private readonly LoginViewModel _vm;public LoginWindow(LoginViewModel vm){InitializeComponent();DataContext=_vm=vm;}private void PasswordChanged(object sender,RoutedEventArgs e)=>_vm.Password=((PasswordBox)sender).Password;}
