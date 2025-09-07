using Microsoft.EntityFrameworkCore;
using ToDoMinimalAPI.Data;
using ToDoMinimalAPI.Endpoints;
using ToDoMinimalAPI.Mappings;
using ToDoMinimalAPI.Services;

var builder = WebApplication.CreateBuilder(args);

//DB context
builder.Services.AddDbContext<TodoDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

//Services
builder.Services.AddScoped<TodoService>();
builder.Services.AddScoped<DbSeeder>();
builder.Services.AddAutoMapper(cfg => { }, typeof(TodoProfile));

builder.Services.AddOpenApi();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "v1");
    });
}

app.UseHttpsRedirection();

//Seeder
var scope = app.Services.CreateScope();
var seeder = scope.ServiceProvider.GetRequiredService<DbSeeder>();
seeder.Seed();



//Todo Endpoints
app.MapTodoEndpoints();

app.Run();

public partial class Program { } //Needed for tests
