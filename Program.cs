using Microsoft.EntityFrameworkCore;
using Stackd.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Register the shared db context (connection string is in appsettings.json)
builder.Services.AddDbContext<StackdDb>(option => option.UseSqlite(builder.Configuration.GetConnectionString("SQLiteConn")));

// AC 991786295 - register the component and review services
builder.Services.AddScoped<IComponentServices, ComponentRepository>();
builder.Services.AddScoped<IReviewServices, ReviewRepository>();

// Anica Janjic 991799177
//I registered the user, project and ticket services classes
builder.Services.AddScoped<IUserServices, UserRepository>();
builder.Services.AddScoped<ITicketServices, TicketRepository>();
builder.Services.AddScoped<IProjectServices, ProjectRepository>();

//Anica Janjic 991799177
//this is used to save and track data over a session
builder.Services.AddDistributedMemoryCache();

//starts session state so the user can remain logged in using HttpContext.Session 
builder.Services.AddSession(options =>
{
    // Keeps the user logged in for 10 minutes before logging them out 
    options.IdleTimeout = TimeSpan.FromMinutes(10);
});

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

//this is used to ensure HTTP.context works across different requests made
app.UseSession();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
