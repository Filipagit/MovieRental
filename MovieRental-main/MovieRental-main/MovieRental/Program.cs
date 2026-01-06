using MovieRental.Data;
using MovieRental.Movie;
using MovieRental.PaymentProviders;
using MovieRental.Rental;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddEntityFrameworkSqlite().AddDbContext<MovieRentalDbContext>();

//builder.Services.AddSingleton<IRentalFeatures, RentalFeatures>();
// RentalFeaturees é Singleton e MovieRentalDBContext é Scoped
//Singleton nao pode depender de um Scoped
builder.Services.AddScoped<IRentalFeatures, RentalFeatures>();

builder.Services.AddScoped<PayPalProvider>();
builder.Services.AddScoped<MbWayProvider>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

using (var client = new MovieRentalDbContext())
{
	client.Database.EnsureCreated();
}

app.Run();
