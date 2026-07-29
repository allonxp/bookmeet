var builder = WebApplication.CreateBuilder(args);

// 加入MVC服務11111
builder.Services.AddControllersWithViews();

// 記憶體儲存預約資料（重啟會清空；正式環境改用SQLite）
builder.Services.AddSingleton<IBookingStore, MemoryBookingStore>();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
