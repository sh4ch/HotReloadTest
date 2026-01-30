using SharedClass;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var users = new List<User>
{
    new User(1, "John Doe", "john@example.com"),
    new User(2, "Jane Smith", "jane@example.com"),
};

app.MapGet("/", () =>
{
    return Results.Text($"{MessageProvider.GetMessage()} \n User API is running! Try /users");
});

app.MapGet("/users", () => users);

app.MapGet("/users/{id}", (int id) => 
    users.FirstOrDefault(u => u.Id == id) 
        is User user ? Results.Ok(user) : Results.NotFound());

app.MapPost("/users", (User user) =>
{
    users.Add(user);
    return Results.Created($"/users/{user.Id}", user);
});

app.Run();

record User(int Id, string Name, string Email);