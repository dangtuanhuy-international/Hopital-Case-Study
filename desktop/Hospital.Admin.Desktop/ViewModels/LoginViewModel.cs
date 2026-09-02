using Hospital.Admin.Desktop.Services;
namespace Hospital.Admin.Desktop.ViewModels;
public sealed class LoginViewModel:IViewModel
{
    private readonly IAuthenticationService _auth;private readonly NavigationService _navigation;private readonly Microsoft.Extensions.Logging.ILogger<LoginViewModel> _log;
    public string Username{get;set;}="";public string Password{get;set;}="";public string Error{get;private set;}="";public bool IsBusy{get;private set;}public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;
    public AsyncCommand LoginCommand{get;}
    public LoginViewModel(IAuthenticationService auth,NavigationService navigation,Microsoft.Extensions.Logging.ILogger<LoginViewModel> log){_auth=auth;_navigation=navigation;_log=log;LoginCommand=new(LoginAsync);}
    private async Task LoginAsync(){Error="";if(string.IsNullOrWhiteSpace(Username)||string.IsNullOrEmpty(Password)){Error="Enter your email and password.";Changed();return;}IsBusy=true;Changed();try{await _auth.LoginAsync(Username.Trim(),Password);Password="";_navigation.ShowMain();}catch(ApiException ex){_log.LogWarning("Login failed for {Username}: status={Status}",Username,ex.StatusCode);Error=ex.Message+(string.IsNullOrEmpty(ex.CorrelationId)?"":$" (Reference: {ex.CorrelationId})");}finally{IsBusy=false;Changed();}}
    private void Changed(){PropertyChanged?.Invoke(this,new(nameof(Error)));PropertyChanged?.Invoke(this,new(nameof(IsBusy)));}
}
public interface IViewModel:System.ComponentModel.INotifyPropertyChanged{}
