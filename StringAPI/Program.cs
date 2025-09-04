var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers(); //enable api services in your application

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers(); //enable the attribute routing. 

app.Run();
