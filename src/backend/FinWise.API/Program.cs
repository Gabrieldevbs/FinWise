var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen(); //Adicionar o Swagger para gerar a documentação da API.

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) //Verifica se a aplicação está em ambiente de desenvolvimento para habilitar o Swagger.
{
    app.MapOpenApi();
    app.UseSwagger(); //Disponibiliza o documento JSON com a definição da API.
    app.UseSwaggerUI(); //Disponibiliza a interface gráfica para visualizar e testar os endpoints da API.
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
