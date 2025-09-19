using System.Security.Cryptography;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

var tarefas = new List<Tarefa>();

var proximoId = 1;

// Get /tarefas - Listar todas as tarefas
app.MapGet("/tarefas", () =>
{
    return Results.Ok(tarefas);
});

// Get /tarefas/{id} - Buscar tarefa por id
app.MapGet("/tarefas/{id:int}", (int id) =>
{
    Tarefa tarefaEncontrada = null;
    foreach (var tarefa in tarefas)
    {
        if (tarefa.Id == id)
        {
            tarefaEncontrada = tarefa;
            return Results.Ok(tarefaEncontrada);
        }
    }
    return Results.NotFound($"Tarefa com id: {id} não encontrada.");
});

// Put /tarefas/id - Atualizar tarefa existente
app.MapPut("/tarefas/{id:int}", (int id, Tarefa tarefaAtualizada) =>
{
    var tarefaExistente = tarefas.FirstOrDefault(tarefa => tarefa.Id == id);
    if (tarefaExistente == null)
        return Results.NotFound($"Tarefa com id: {id} não encontrada.");
    tarefaExistente.Titulo = tarefaAtualizada.Titulo;
    tarefaExistente.Descricao = tarefaAtualizada.Descricao;
    tarefaExistente.Concluida = tarefaAtualizada.Concluida;
    return Results.Ok(tarefaExistente);
});

// Post /tarefas - criar tarefa
app.MapPost("/tarefas", (Tarefa novaTarefa) =>
{
    // Validaçaõ basica
    if (string.IsNullOrEmpty(novaTarefa.Titulo))
        return Results.BadRequest($"O titulo é obrigatório!");
    // Configurar propriedades automaticas
    novaTarefa.Id = proximoId++;
    novaTarefa.DataCriacao = DateTime.Now;
    novaTarefa.Concluida = false;
    tarefas.Add(novaTarefa);
    return Results.Created($"/tarefas/{novaTarefa.Id}", novaTarefa);
});

// Delete /tarefa/id - Excluir a tarefa
app.MapDelete("/tarefa/{id:int}", (int id) => 
{
    var tarefa = tarefas.FirstOrDefault(t => t.Id == id);
    if (tarefa == null)
        return Results.NotFound($"Tarefa com id: {id} não encontrada");
    tarefas.Remove(tarefa);
    return Results.NoContent();
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();