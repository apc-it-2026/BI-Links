using BI_REPORTS_API.Reposit;
using BI_REPORTS_API.Model;
using BI_REPORTS_API.Service;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options => 
{  
    options.AddPolicy("MyPolicy", builder => 
    {  
        // builder.WithOrigins("http://localhost:3000/").AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
        builder.WithOrigins("http://localhost:5173").AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
        //  builder.WithOrigins("http://10.30.2.247:8000/").AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod(); 
        // builder.WithOrigins("https://10.3.5.248:8008/").WithMethods("POST","GET","PUT","DELETE").AllowAnyHeader();
    }); 
}); 

builder.Services.AddScoped<IBI, BISevice>();  
var app = builder.Build();
app.UseCors("MyPolicy");  
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
