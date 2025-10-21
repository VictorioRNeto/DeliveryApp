using DeliveryApp.Service;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IMongoClient>(s => new MongoClient("mongodb+srv://victorioriccinetorcc_db_user:<db_password>@areadedesenvolvimento.m6betgo.mongodb.net/?retryWrites=true&w=majority&appName=AreaDeDesenvolvimento"));

builder.Services.AddSingleton<EntregaService>();


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();