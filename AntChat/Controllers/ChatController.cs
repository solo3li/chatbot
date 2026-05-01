using AntChat.Data;
using AntChat.Models;
using AntChat.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Threading.Channels;

namespace AntChat.Controllers
{
    [Authorize]
    public class ChatController : Controller
    {
        private readonly AppDbContext _context;
        private readonly GeminiService _geminiService;
        private readonly IServiceScopeFactory _scopeFactory;
        private static readonly Channel<object> _sseChannel = Channel.CreateUnbounded<object>();

        public ChatController(AppDbContext context, GeminiService geminiService, IServiceScopeFactory scopeFactory)
        {
            _context = context;
            _geminiService = geminiService;
            _scopeFactory = scopeFactory;
        }

        [HttpGet]
        public async Task<IActionResult> Sessions()
        {
            var username = User.Identity?.Name;
            var sessions = await _context.ChatSessions
                .Where(s => s.Username == username)
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();
            return Json(sessions);
        }

        [HttpPost]
        public async Task<IActionResult> CreateSession()
        {
            var session = new ChatSession
            {
                Username = User.Identity?.Name ?? "Anonymous",
                Title = "New Chat"
            };
            _context.ChatSessions.Add(session);
            await _context.SaveChangesAsync();
            return Json(session);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteSession(Guid sessionId)
        {
            var session = await _context.ChatSessions.FindAsync(sessionId);
            if (session == null || session.Username != User.Identity?.Name) return NotFound();

            _context.ChatSessions.Remove(session);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> History(Guid sessionId)
        {
            var messages = await _context.Messages
                .Where(m => m.ChatSessionId == sessionId)
                .OrderBy(m => m.Timestamp)
                .ToListAsync();
            return Json(messages);
        }

        [HttpPost]
        public async Task<IActionResult> Send(Guid sessionId, string content)
        {
            if (string.IsNullOrWhiteSpace(content)) return BadRequest();

            var session = await _context.ChatSessions.FindAsync(sessionId);
            if (session == null) return NotFound();

            // Update title if it's the first message
            if (session.Title == "New Chat")
            {
                session.Title = content.Length > 30 ? content.Substring(0, 27) + "..." : content;
                await _context.SaveChangesAsync();
            }

            var userMessage = new Message
            {
                Content = content,
                Username = User.Identity?.Name ?? "Anonymous",
                Timestamp = DateTime.UtcNow,
                ChatSessionId = sessionId
            };

            _context.Messages.Add(userMessage);
            await _context.SaveChangesAsync();
            
            await _sseChannel.Writer.WriteAsync(new { type = "message", sessionId, data = userMessage });
            
            _ = Task.Run(async () =>
            {
                var messageId = Guid.NewGuid().ToString();
                var fullContent = new System.Text.StringBuilder();

                try
                {
                    await foreach (var chunk in _geminiService.StreamResponseAsync(content))
                    {
                        fullContent.Append(chunk);
                        await _sseChannel.Writer.WriteAsync(new 
                        { 
                            type = "stream", 
                            sessionId,
                            id = messageId, 
                            username = "Gemini", 
                            content = fullContent.ToString(),
                            isFinal = false
                        });
                    }

                    using (var scope = _scopeFactory.CreateScope())
                    {
                        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                        db.Messages.Add(new Message
                        {
                            Content = fullContent.ToString(),
                            Username = "Gemini",
                            Timestamp = DateTime.UtcNow,
                            ChatSessionId = sessionId
                        });
                        await db.SaveChangesAsync();
                    }
                    
                    await _sseChannel.Writer.WriteAsync(new 
                    { 
                        type = "stream", 
                        sessionId,
                        id = messageId, 
                        username = "Gemini", 
                        content = fullContent.ToString(),
                        isFinal = true
                    });
                }
                catch (Exception ex)
                {
                    await _sseChannel.Writer.WriteAsync(new { type = "error", sessionId, message = ex.Message });
                }
            });
            
            return Ok();
        }

        [HttpGet]
        public async Task Stream(CancellationToken cancellationToken)
        {
            Response.ContentType = "text/event-stream";
            var writer = new StreamWriter(Response.Body);
            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

            while (!cancellationToken.IsCancellationRequested)
            {
                var update = await _sseChannel.Reader.ReadAsync(cancellationToken);
                var json = JsonSerializer.Serialize(update, options);
                await writer.WriteAsync($"data: {json}\n\n");
                await writer.FlushAsync();
            }
        }
    }
}
