using DreamTranslatorApi.Data;
using DreamTranslatorApi.Models;
using DreamTranslatorApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DreamTranslatorApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DreamsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly GeminiDreamService _geminiDreamService;

        public DreamsController(AppDbContext context, GeminiDreamService geminiDreamService)
        {
            _context = context;
            _geminiDreamService = geminiDreamService;
        }

        // Request model for creating a dream
        public class CreateDreamRequest
        {
            public int UserId { get; set; }
            public string DreamText { get; set; } = null!;
        }

        // Response model for creating a dream + interpretation
        public class CreateDreamResponse
        {
            public int DreamId { get; set; }
            public int UserId { get; set; }
            public string DreamText { get; set; } = null!;
            public DateTime CreatedAt { get; set; }

            public int InterpretationId { get; set; }
            public string ModelName { get; set; } = null!;
            public string InterpretationText { get; set; } = null!;
        }

        // POST: api/dreams
        [HttpPost]
        public async Task<IActionResult> CreateDream([FromBody] CreateDreamRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // 1) Check if user exists
            var userExists = await _context.Users.AnyAsync(u => u.UserId == request.UserId);
            if (!userExists)
            {
                return BadRequest($"User with id {request.UserId} does not exist.");
            }

            // 2) Save dream
            var dream = new Dream
            {
                UserId = request.UserId,
                DreamText = request.DreamText,
                CreatedAt = DateTime.UtcNow
            };

            _context.Dreams.Add(dream);
            await _context.SaveChangesAsync();   // DreamId generated here

            // 3) Ask Gemini for interpretation (always English)
            string interpretationText;
            try
            {
                interpretationText = await _geminiDreamService.GetDreamInterpretationAsync(dream.DreamText);
            }
            catch (Exception ex)
            {
                // If Gemini fails, dream stays in DB; we just return an error
                return StatusCode(500, $"Dream saved, but AI interpretation failed: {ex.Message}");
            }

            // 4) Save interpretation
            var interpretation = new Interpretation
            {
                DreamId = dream.DreamId,
                ModelName = "gemini-2.0-flash",
                InterpretationText = interpretationText,
                Emotion = null,
                MainSymbols = null,
                CreatedAt = DateTime.UtcNow
            };

            _context.Interpretations.Add(interpretation);
            await _context.SaveChangesAsync();

            // 5) Combined response
            var response = new CreateDreamResponse
            {
                DreamId = dream.DreamId,
                UserId = dream.UserId,
                DreamText = dream.DreamText,
                CreatedAt = dream.CreatedAt,
                InterpretationId = interpretation.InterpretationId,
                ModelName = interpretation.ModelName ?? "gemini-2.0-flash",
                InterpretationText = interpretation.InterpretationText
            };

            return Ok(response);
        }

        // GET: api/dreams/user/1
        [HttpGet("user/{userId:int}")]
        public async Task<IActionResult> GetDreamsByUser(int userId)
        {
            var dreams = await _context.Dreams
                .Where(d => d.UserId == userId)
                .OrderByDescending(d => d.CreatedAt)
                .ToListAsync();

            return Ok(dreams);
        }

        // GET: api/dreams/{dreamId}/interpretations
        [HttpGet("{dreamId:int}/interpretations")]
        public async Task<IActionResult> GetInterpretationsForDream(int dreamId)
        {
            var interpretations = await _context.Interpretations
                .Where(i => i.DreamId == dreamId)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();

            if (!interpretations.Any())
            {
                return NotFound($"No interpretations found for dream {dreamId}.");
            }

            return Ok(interpretations);
        }
    }
}