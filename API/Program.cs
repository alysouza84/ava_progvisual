var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
    options.AddPolicy("AcessoTotal", config => config.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

builder.Services.AddDbContext<AppDataContext>();

var app = builder.Build();

app.UseCors("AcessoTotal");

// Listar
app.MapGet("/api/imc/listar", (AppDataContext ctx) =>
{
    return Results.Ok(ctx.Pessoas.ToList());
});

// Cadastrar
app.MapPost("/api/imc/cadastrar", (Pessoa pessoa, AppDataContext ctx)=>
{
   pessoa.Imc = pessoa.Peso/(pessoa.Altura*pessoa.Altura);
   pessoa.Classificacao = ClassificacaoImc(pessoa.Imc);
   ctx.Pessoas.Add(pessoa);
   ctx.SaveChanges();
   return Results.Created("", pessoa); 
});

//Buscar por Status GET – /api/imc/listarporstatus/{classificacao}
app.MapGet("/api/imc/listarporstatus/{classificacao}", (string Classificacao, AppDataContext ctx) =>
{
   Pessoa? pessoa = ctx.Pessoas.FirstOrDefault(p => p.Classificacao == Classificacao);
   if (pessoa is null)
        return Results.NotFound("Pessoa não encontrada");
    return Results.Ok(pessoa); 
});

// Alterar altura e peso // PUT – /api/imc/alterar/{id}
app.MapPut("/api/imc/alterar/{id}", (int id, Pessoa dados, AppDataContext ctx) =>
{
   Pessoa? pessoa = ctx.Pessoas.Find(id);
   if (pessoa is null)
        return Results.NotFound("Pessoa não encontrada");
    pessoa.Altura = dados.Altura;
    pessoa.Peso = dados.Peso;
    pessoa.Imc = pessoa.Peso/(pessoa.Altura*pessoa.Altura);
    pessoa.Classificacao = ClassificacaoImc(pessoa.Imc);
    ctx.SaveChanges();
    return Results.Ok(pessoa); 
});

app.MapGet("/", () => "API - IMC");

app.Run();

static string ClassificacaoImc(double Imc)
{
    if (Imc < 18.5)
        return "Magreza";
    else if (Imc >= 18.5 && Imc < 25)
        return "Normal";
    else if (Imc >= 25 && Imc < 30)
        return "Sobrepeso";
    else
        return "Obesidade";
}

static double CalculoImc(Pessoa pessoa)
{
    double Imc = pessoa.Peso / (pessoa.Altura * pessoa.Altura);
    return Imc;
}