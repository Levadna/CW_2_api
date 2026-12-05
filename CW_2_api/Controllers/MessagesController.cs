using CW_2_api.Models;
using Microsoft.AspNetCore.Mvc;

namespace CW_2_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MessagesController : ControllerBase
    {
        private static List<Message> messages = new List<Message>();

        [HttpGet]
        public async Task<IActionResult> GetAllMessages()
        {
            return Ok(messages);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetMessagesById(int id)
        {
            var message = messages.FirstOrDefault(m => m.Id == id);
            if (message == null)
            {
                return NotFound();
            }
            return Ok(message);
        }

        [HttpGet("from/{from}")]
        public async Task<IActionResult> GetMessagesByFrom([FromRoute] string from)
        {
            var filteredMessages = messages.Where(m => m.From.Equals(from, StringComparison.OrdinalIgnoreCase)).ToList();
            return Ok(filteredMessages);
        }

        [HttpPost]
        public async Task<IActionResult> CreateMessage([FromBody] Message message)
        {
            message.Id = messages.Count > 0 ? messages.Max(m => m.Id) + 1 : 1;
            message.DateTime = DateTime.Now;
            messages.Add(message);
            return Created($"/api/messages/{message.Id}", message);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteMessage([FromRoute] int id)
        {
            var messageToRemove = messages.FirstOrDefault(m => m.Id == id);
            if (messageToRemove == null)
            {
                return NotFound();
            }
            messages.Remove(messageToRemove);
            return NoContent();
        }
 
        [HttpGet("filter")]
        public async Task<IActionResult> FilterMessages([FromQuery] MessageFilter filter)
        {
            var filteredMessages = messages.AsQueryable();

            if (!string.IsNullOrEmpty(filter.From))
            {
                filteredMessages = filteredMessages.Where(m => m.From.Equals(filter.From, StringComparison.OrdinalIgnoreCase));
            }

            if (filter.Date.HasValue)
            {
                filteredMessages = filteredMessages.Where(m => m.DateTime.Date == filter.Date.Value.Date);
            }

            if (!string.IsNullOrEmpty(filter.Text))
            {
                filteredMessages = filteredMessages.Where(m => m.Text.Contains(filter.Text, StringComparison.OrdinalIgnoreCase));
            }
            ///
            if (!string.IsNullOrEmpty(filter.To))
            {
                filteredMessages = filteredMessages.Where(m => m.To.Equals(filter.To, StringComparison.OrdinalIgnoreCase));
            }

            if (filter.Delivered.HasValue)
            {
                filteredMessages = filteredMessages.Where(m => m.Delivered == filter.Delivered.Value);
            }

            return Ok(filteredMessages.ToList());
        }


    }
}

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