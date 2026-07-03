using ClientAppAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Registers MVC/Web API controller support.
builder.Services.AddControllers();

// Registers CarsService in the dependency injection container.
// AddSingleton means one shared instance is used for the whole application lifetime.
// Because of that, our in-memory _cars list keeps changes while the app is running.
builder.Services.AddSingleton<CarsService>();

// Swagger services let us generate and view API documentation in development.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS allows the Angular frontend on localhost:4200 to call this API from the browser.
// Without this, the browser would block requests coming from another origin/port.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularDev", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // Enables the generated Swagger JSON and Swagger UI page.
    // This is useful for testing the API without the frontend.
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Redirects HTTP requests to HTTPS.
app.UseHttpsRedirection();

// Applies the CORS policy before requests reach the controllers.
app.UseCors("AngularDev");

app.UseAuthorization();

// Maps controller routes such as /api/cars.
app.MapControllers();

app.Run();
