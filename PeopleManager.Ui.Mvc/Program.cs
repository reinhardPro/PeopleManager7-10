using PeopleManager.Sdk;
using PeopleManager.Ui.Mvc.Settings;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddHttpClient("PeopleManagerApi", client =>
{
    var apiSettings = builder.Configuration.GetSection(nameof(ApiSettings)).Get<ApiSettings>();
    if (string.IsNullOrWhiteSpace(apiSettings?.BaseUrl))
    {
        throw new InvalidOperationException("ApiSettings:BaseUrl configuration is missing.");
    }
    client.BaseAddress = new Uri(apiSettings.BaseUrl);
});

builder.Services.AddScoped<FunctionSdkService>();
builder.Services.AddScoped<PersonSdkService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
