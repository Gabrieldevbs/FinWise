using FinWise.Application;
using FinWise.Infra;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Options;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new FinWise.API.Converters.StringConverter());
}); //Adiciona o suporte a controladores e configura as opções de serialização JSON, incluindo um conversor personalizado para strings.
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen(); //Adicionar o Swagger para gerar a documentação da API.
builder.Services.AddApplication(); // Adiciona as dependências do projeto Application.
builder.Services.AddInfra(builder.Configuration); // Adiciona as dependências do projeto Infra.

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var SupportedCultures = new List<CultureInfo>
    {
        new CultureInfo("pt-BR"), new CultureInfo("en"), new CultureInfo("es")
    };

    //Aqui eu estou definindo a cultura padrão da aplicação como inglês (en).
    //Isso significa que, se o cliente não especificar uma cultura preferida ou ter alguma cultura que o sistema não suporta,
    //a aplicação usará o inglês como padrão.
    options.DefaultRequestCulture = new RequestCulture("en");
    options.SupportedCultures = SupportedCultures;
    options.SupportedUICultures = SupportedCultures;

    //Aqui eu estou definindo que a aplicação deve usar o cabeçalho "Accept-Language"
    //da requisição HTTP para determinar a cultura preferida do cliente.
    options.RequestCultureProviders = [new AcceptLanguageHeaderRequestCultureProvider()];
});


//Aqui eu estou adicionando o filtro de exceção personalizado ExceptionFilter ao pipeline de requisições da aplicação.
builder.Services.AddMvc(options =>
{
    options.Filters.Add<FinWise.API.Controllers.Filters.ExceptionFilter>();
});

builder.Services.AddRouting(options =>
{
    options.LowercaseUrls = true; //Aqui eu estou configurando a aplicação para gerar URLs em letras minúsculas.
});

var app = builder.Build();

//Aqui eu estou obtendo as opções de localização configuradas anteriormente e aplicando-as ao pipeline de requisições da aplicação.
var LocalizationOptions = app.Services.GetRequiredService<IOptions<RequestLocalizationOptions>>();
app.UseRequestLocalization(LocalizationOptions.Value);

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
