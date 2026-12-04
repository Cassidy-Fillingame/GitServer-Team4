using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using AssignmentSubmissions.Web;
using AssignmentSubmissions.Web.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddOidcAuthentication(options =>
{
    builder.Configuration.Bind("OIDC", options.ProviderOptions);
    options.UserOptions.RoleClaim = "role";
    var apiScope = builder.Configuration["OIDC:ApiScope"];
    if (!string.IsNullOrWhiteSpace(apiScope))
    {
        options.ProviderOptions.DefaultScopes.Add(apiScope);
    }
});

builder.Services.AddScoped(sp =>
{
    var apiUrl = builder.Configuration["ApiUrl"] ?? "https://localhost:5001";
    return new HttpClient { BaseAddress = new Uri(apiUrl) };
});
builder.Services.AddScoped<SubmissionApiClient>();

await builder.Build().RunAsync();
