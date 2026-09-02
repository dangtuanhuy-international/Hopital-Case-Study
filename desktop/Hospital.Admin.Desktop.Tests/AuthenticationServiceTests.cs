using System.Net;using System.Text;using Hospital.Admin.Desktop.Services;
namespace Hospital.Admin.Desktop.Tests;
public sealed class AuthenticationServiceTests
{
 [Fact]public async Task Login_stores_real_token_response_in_session(){var store=new TokenStore();var handler=new StubHandler(new HttpResponseMessage(HttpStatusCode.OK){Content=new StringContent("{\"accessToken\":\"access\",\"refreshToken\":\"refresh\",\"expiresIn\":3600}",Encoding.UTF8,"application/json")});var service=new AuthenticationService(new Factory(new HttpClient(handler){BaseAddress=new Uri("https://localhost/")}),store);await service.LoginAsync("admin@hospital.local","test-password");Assert.Equal("access",store.AccessToken);Assert.Equal("refresh",store.RefreshToken);Assert.True(store.ExpiresAt>DateTimeOffset.UtcNow);}
 [Fact]public async Task Login_maps_unauthorized_to_safe_message(){var handler=new StubHandler(new HttpResponseMessage(HttpStatusCode.Unauthorized){Content=new StringContent("{}",Encoding.UTF8,"application/json")});var service=new AuthenticationService(new Factory(new HttpClient(handler){BaseAddress=new Uri("https://localhost/")}),new TokenStore());var ex=await Assert.ThrowsAsync<ApiException>(()=>service.LoginAsync("user","wrong"));Assert.Equal("Invalid email or password.",ex.Message);}
 private sealed class Factory(HttpClient client):IHttpClientFactory{public HttpClient CreateClient(string name)=>client;}
 private sealed class StubHandler(HttpResponseMessage response):HttpMessageHandler{protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken cancellationToken)=>Task.FromResult(response);}
}
