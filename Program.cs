using Microsoft.EntityFrameworkCore;
using PayEFCoreWeb.Data;
using PayEFCoreWeb.Services;

var builder = WebApplication.CreateBuilder(args);

// Register MVC
builder.Services.AddControllersWithViews();

// Register EF Core — reads connection string from appsettings.json
builder.Services.AddDbContext<PayrollDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("PayrollDatabase")));

// Register EmployeeService for dependency injection
builder.Services.AddScoped<EmployeeService>();

var app = builder.Build();

// Ensure the database and tables exist on startup
// (replaces PayrollProgram.cs DbContext.Database.EnsureCreated())
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PayrollDbContext>();
    db.Database.EnsureCreated();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
