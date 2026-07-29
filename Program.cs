using Microsoft.AspNetCore.Builder;
using MeetingBooking.Model;
using MeetingBooking.Store;

var builder = WebApplication.CreateBuilder(args);

// 註冊記憶體儲存庫
builder.Services.AddSingleton<IBookingStore, MemoryBookingStore>();

var app = builder.Build();

// 取得所有預約
app.MapGet("/api/bookings", (IBookingStore store) => Results.Ok(store.GetAll()));

// 依Id查詢
app.MapGet("/api/bookings/{id:int}", (int id, IBookingStore store) =>
{
    var booking = store.GetById(id);
    return booking is not null ? Results.Ok(booking) : Results.NotFound();
});

// 新增預約
app.MapPost("/api/bookings", (Booking input, IBookingStore store) =>
{
    if (store.IsTimeConflict(input.RoomName, input.StartTime, input.EndTime))
    {
        return Results.BadRequest("時段衝突，無法建立預約");
    }
    var result = store.Create(input);
    return Results.Created($"/api/bookings/{result.Id}", result);
});

// 刪除預約
app.MapDelete("/api/bookings/{id:int}", (int id, IBookingStore store) =>
{
    var success = store.Delete(id);
    return success ? Results.NoContent() : Results.NotFound();
});

app.Run();
