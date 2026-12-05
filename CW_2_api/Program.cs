using CW_2_api.Models;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();

app.Run();

//app.MapGet("/api/messages", async () =>
//{
//    return Results.Ok(messages);
//});

//app.MapGet("/api/messages/{id:int}", async ([FromRoute] int id) =>
//{
//    var message = messages.FirstOrDefault(m => m.Id == id);
//    if (message == null)
//    {
//        return Results.NotFound();
//    }
//    return Results.Ok(message);
//});

//// api/messages/from/test@test.com
//app.MapGet("/api/messages/from/{from}", async ([FromRoute] string from) =>
//{
//    var filteredMessages = messages.Where(m => m.From.Equals(from, StringComparison.OrdinalIgnoreCase)).ToList();
//    return Results.Ok(filteredMessages);
//});


//app.MapPost("/api/messages", async ([FromBody] Message message) =>
//{
//    message.Id = messages.Count > 0 ? messages.Max(m => m.Id) + 1 : 1;
//    message.DateTime = DateTime.Now;
//    messages.Add(message);
//    return Results.Created($"/api/messages/{message.Id}", message);

//    //201 Created - Location: /api/messages/{id} + body (message)
//});

//app.MapDelete("/api/messages/{id:int}", async ([FromRoute] int id) =>
//{
//    var message = messages.FirstOrDefault(m => m.Id == id);
//    if (message == null)
//    {
//        return Results.NotFound();
//    }
//    messages.Remove(message);
//    return Results.NoContent();
//});
