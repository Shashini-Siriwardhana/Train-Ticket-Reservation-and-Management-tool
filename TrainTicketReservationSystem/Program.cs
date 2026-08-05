using Microsoft.EntityFrameworkCore;
using TrainTicketReservationSystem.Services.Bookings;
using TrainTicketReservationSystem.Services.Journeys;
using TrainTicketReservationSystem.Services.Reports;
using TrainTicketReservationSystem.Services.SpecialRequests;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient<IBookingApiClient, BookingApiClient>(
  client =>
  {
    client.BaseAddress = new Uri(builder.Configuration["BookingApi:BaseUrl"]);
  });

builder.Services.AddHttpClient<IJourneyApiClient, JourneyApiClient>(
  client =>
  {
    client.BaseAddress = new Uri(builder.Configuration["JourneyApi:BaseUrl"]);
  });

builder.Services.AddHttpClient<ISpecialRequestApiClient, SpecialRequestApiClient>(
    client =>
    {
      client.BaseAddress = new Uri(builder.Configuration["BookingApi:BaseUrl"]);
    });

builder.Services.AddHttpClient<
    IReportApiClient,
    ReportApiClient>(
        client =>
        {
          client.BaseAddress = new Uri(builder.Configuration["BookingApi:BaseUrl"]);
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
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
