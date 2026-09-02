using System.Windows;using Hospital.Admin.Desktop.Services;using Hospital.Admin.Desktop.ViewModels;
namespace Hospital.Admin.Desktop.Views;public partial class MainWindow:Window{private readonly ShellViewModel _vm;public MainWindow(ShellViewModel vm,NavigationService navigation){InitializeComponent();DataContext=_vm=vm;navigation.Initialize();Loaded+=async(_,_)=>await _vm.InitializeAsync();}}
