using AutoMapper;
using HSP.BAL.Implementation;
using HSP.BAL.Interface;
using HSP.DAL;
using HSP.DAL.Helper;
using HSP.DAL.Implementation;
using HSP.DAL.Interface;
using HSP.DAL.Model;
using HSP.DAL.Model.IdentityModel;
using HSP.Presentation.Helper;
using HSP.Presentation.Profiles;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();
builder.Services.AddDbContext<ApplicationDbContext>(x => x.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 6;


}).AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();
builder.Services.AddScoped(typeof(IGenericRepo<>),typeof(GenericRepo<>));
builder.Services.AddScoped<IServiceRepo,ServiceRepo>();
builder.Services.AddScoped<IRequestRepo,RequestRepo>();
builder.Services.AddAutoMapper(typeof(RequestProfile));
builder.Services.AddAutoMapper(typeof(RatingProfile));
builder.Services.AddAutoMapper(typeof(ServiceProfile));
builder.Services.AddScoped<IRequestService, RequestService>();
builder.Services.AddScoped<IRatingRepo, RatingRepo>();
builder.Services.AddScoped<ICategoryRepo, CategoryRepo>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);   
    options.SlidingExpiration = true;                    
    options.LoginPath = "/Authentication/Login";
   
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
using (var scope = app.Services.CreateScope())
{
   var roleManager= scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var ServiceRepo = scope.ServiceProvider.GetRequiredService<IServiceRepo>();
    var CategoryRepo=scope.ServiceProvider.GetRequiredService<ICategoryRepo>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

   await  IdentitySeeder.AddRoles(roleManager);
    await ServiceSeeder.AddServices(CategoryRepo, ServiceRepo);
    await IdentitySeeder.AddAdmin(userManager);
}
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseMiddleware<RoleMiddleware>();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


app.Run();
