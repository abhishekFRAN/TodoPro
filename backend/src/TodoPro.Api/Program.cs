using MongoDB.Driver;
using TodoPro.Api.Data;
using TodoPro.Api.Models;
using TodoPro.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Register controllers
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var mongoSettings = builder.Configuration
    .GetSection("MongoDbSettings")
    .Get<MongoDbSettings>()
    ?? throw new InvalidOperationException(
        "MongoDB configuration is missing."
    );

builder.Services.AddSingleton<IMongoClient>(_ =>
    new MongoClient(mongoSettings.ConnectionString)
);

builder.Services.AddSingleton<IMongoDatabase>(serviceProvider =>
{
    var client = serviceProvider.GetRequiredService<IMongoClient>();

    return client.GetDatabase(mongoSettings.DatabaseName);
});

builder.Services.AddSingleton<IMongoCollection<Todo>>(sp =>
{
    var database = sp.GetRequiredService<IMongoDatabase>();
    return database.GetCollection<Todo>("todos");
});

builder.Services.AddScoped<TodoService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
     {
         options.SwaggerEndpoint(
             "/openapi/v1.json",
             "TodoPro API v1"
         );
     });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// MongoDB connection test
app.MapGet("/api/health/database", async (IMongoDatabase database) =>
{
    await database.RunCommandAsync<MongoDB.Bson.BsonDocument>(
        new MongoDB.Bson.BsonDocument("ping", 1)
    );

    return Results.Ok(new
    {
        message = "MongoDB connection successful!",
        database = database.DatabaseNamespace.DatabaseName
    });
});

app.Run();