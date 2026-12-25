using Microsoft.EntityFrameworkCore;
using WorldStore.Business.IRepository;
using WorldStore.Business.Repository;
using WorldStore.DataAccess;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//string conStudentString = builder.Configuration.GetConnectionString("StudentConnection");
//builder.Services.AddDbContext<StudentDBcontext>(option =>
//option.UseSqlServer(conStudentString));

string conWorldStoreString = builder.Configuration.GetConnectionString("WorldStoreConnection");
builder.Services.AddDbContext<WorldStoreDBcontext>(option =>
option.UseSqlServer(conWorldStoreString));

builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
