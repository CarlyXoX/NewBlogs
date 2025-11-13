
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;


// Connection info stored in appsettings.json
IConfiguration configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
// Register the DataContext service
builder.Services.AddDbContext<DataContext>(options => options.UseSqlServer(configuration["Data:Blog:ConnectionString"]));
builder.Services.AddDbContext<AppIdentityDbContext>(options => options.UseSqlServer(configuration["Data:AppIdentity:ConnectionString"]));
builder.Services.AddIdentity<AppUser, IdentityRole>().AddEntityFrameworkStores<AppIdentityDbContext>().AddDefaultTokenProviders();
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

    // 1. Create Moderator role if it doesn't exist
    if (!await roleManager.RoleExistsAsync("Moderator"))
    {
        await roleManager.CreateAsync(new IdentityRole("Moderator"));
    }

    // 2. Optionally create a default moderator user
    var modUserEmail = "moderator@example.com"; // change as needed
    var modUser = await userManager.FindByEmailAsync(modUserEmail);
    if (modUser == null)
    {
        modUser = new AppUser
        {
            UserName = modUserEmail,
            Email = modUserEmail,
            EmailConfirmed = true
        };
        await userManager.CreateAsync(modUser, "Moderator123!"); // default password
    }

    // 3. Assign user to Moderator role if not already assigned
    if (!await userManager.IsInRoleAsync(modUser, "Moderator"))
    {
        await userManager.AddToRoleAsync(modUser, "Moderator");
    }
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
