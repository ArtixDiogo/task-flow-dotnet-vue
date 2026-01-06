using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// 1. Configuração de Serviços
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirTudo",
        builder => builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

// 2. Configuração do Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("PermitirTudo");
app.UseHttpsRedirection();

// 3. Simulação de Banco de Dados 
var tarefas = new List<Tarefa>
{
    new Tarefa { Id = 1, Titulo = "Implementar autenticacao JWT", Concluido = false },
    new Tarefa { Id = 2, Titulo = "Refatorar estrutura do banco de dados", Concluido = true }
};

// 4. Endpoints da API

// GET: Pegar todas as tarefas
app.MapGet("/tarefas", () => tarefas)
.WithName("GetTarefas");

// POST: Criar nova tarefa
app.MapPost("/tarefas", (Tarefa tarefa) =>
{
    tarefa.Id = tarefas.Count > 0 ? tarefas.Max(t => t.Id) + 1 : 1;
    tarefas.Add(tarefa);
    return Results.Created($"/tarefas/{tarefa.Id}", tarefa);
})
.WithName("CriarTarefa");

// PUT: Atualizar tarefa 
app.MapPut("/tarefas/{id}", (int id, Tarefa tarefaAtualizada) =>
{
    var tarefa = tarefas.FirstOrDefault(t => t.Id == id);
    if (tarefa is null) return Results.NotFound();

    tarefa.Titulo = tarefaAtualizada.Titulo;
    tarefa.Concluido = tarefaAtualizada.Concluido;
    return Results.Ok(tarefa);
})
.WithName("AtualizarTarefa");

// DELETE: Remover tarefa
app.MapDelete("/tarefas/{id}", (int id) =>
{
    var tarefa = tarefas.FirstOrDefault(t => t.Id == id);
    if (tarefa is null) return Results.NotFound();

    tarefas.Remove(tarefa);
    return Results.Ok();
})
.WithName("DeletarTarefa");

app.Run();

// 5. Modelo de Dados
class Tarefa
{
    public int Id { get; set; }
    public string Titulo { get; set; }
    public bool Concluido { get; set; }
}