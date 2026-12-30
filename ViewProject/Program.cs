using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

// فعال کردن Controller و View
builder.Services.AddControllersWithViews();

//--------------------------------------------------------------------------
// ایجاد Cache مورد نیاز Session
builder.Services.AddDistributedMemoryCache();

// تعریف و تنظیم Session
builder.Services.AddSession(options =>
{
	// مدت زمان عدم فعالیت Session
	options.IdleTimeout = TimeSpan.FromMinutes(30);

	// عدم دسترسی مستقیم JavaScript
	// به Cookie مربوط به Session
	options.Cookie.HttpOnly = true;

	// ضروری بودن Cookie برای عملکرد Session
	options.Cookie.IsEssential = true;
});
//--------------------------------------------------------------------------


var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Home/Error");
	app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

// مسیر پوشه Content
var contentPath = Path.Combine(
    builder.Environment.ContentRootPath,
    "Content"
);

// فقط در صورت وجود پوشه، StaticFiles را فعال کن
if (Directory.Exists(contentPath))
{
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(contentPath),
        RequestPath = "/Content"
    });
}

app.UseRouting();

//--------------------------------------------------------------------------
// فعال کردن Middleware مربوط به Session
app.UseSession();
//--------------------------------------------------------------------------

app.UseAuthorization();

// تعریف Route پیش فرض
app.MapControllerRoute(
	name: "default",
	pattern: "{controller=Home}/{action=Home}/{id?}");

app.Run();
