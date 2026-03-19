using TheaterTicketSystem.API.Repositories;

var builder = WebApplication.CreateBuilder(args);

// -- Services --
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Theater Ticket System API", Version = "v1" });
});

// -- DI: Repositories --
builder.Services.AddSingleton<DbConnectionFactory>();
builder.Services.AddScoped<PerformanceRepository>();
builder.Services.AddScoped<SeatTypeRepository>();
builder.Services.AddScoped<BookingRepository>();
builder.Services.AddScoped<SeatAssignmentRepository>();

// -- CORS: cho phep WinForms goi API --
builder.Services.AddCors(opts =>
    opts.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Theater API v1"));

app.UseCors();
app.MapControllers();

app.Run();
