using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketManagementAPI.Data;
using TicketManagementAPI.Models;
using TicketManagementAPI.Models.DTOs;

namespace TicketManagementAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CommentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CommentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1) POST /api/tickets/{ticketId}/comments
        [HttpPost("/api/tickets/{ticketId}/comments")]
        public async Task<IActionResult> CreateComment(int ticketId, [FromBody] CommentCreateDto dto)
        {
            var ticket = await _context.Tickets.FindAsync(ticketId);
            if (ticket == null)
                return NotFound(new { message = "Ticket not found" });

            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            string userRole = User.FindFirstValue(ClaimTypes.Role)!;

            // Role restrictions
            // MANAGER can comment on any ticket (no check needed for MANAGER)
            
            // SUPPORT can comment only on tickets assigned to them
            if (userRole == UserRole.SUPPORT.ToString() && ticket.AssignedToId != userId)
                return Forbidden("Support agents can only comment on tickets assigned to them.");

            // USER can comment only on tickets created by them
            if (userRole == UserRole.USER.ToString() && ticket.CreatedById != userId)
                return Forbidden("Users can only comment on their own tickets.");

            var comment = new TicketComment
            {
                TicketId = ticketId,
                UserId = userId,
                Comment = dto.Comment,
                CreatedAt = DateTime.UtcNow
            };

            _context.TicketComments.Add(comment);
            await _context.SaveChangesAsync();

            return StatusCode(201);
        }

        
        [HttpGet("/api/tickets/{ticketId}/comments")]
        public async Task<IActionResult> GetTicketComments(int ticketId)
        {
            var ticket = await _context.Tickets
                .Include(t => t.Comments)
                    .ThenInclude(c => c.User)
                .FirstOrDefaultAsync(t => t.Id == ticketId);

            if (ticket == null)
                return NotFound(new { message = "Ticket not found" });

            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            string userRole = User.FindFirstValue(ClaimTypes.Role)!;

            // Same role restrictions as POST
            if (userRole == UserRole.SUPPORT.ToString() && ticket.AssignedToId != userId)
                return Forbidden("Support agents can only view comments on tickets assigned to them.");

            if (userRole == UserRole.USER.ToString() && ticket.CreatedById != userId)
                return Forbidden("Users can only view comments on their own tickets.");

            var response = ticket.Comments.Select(c => new CommentResponseDto
            {
                Id = c.Id,
                TicketId = c.TicketId,
                UserId = c.UserId,
                UserName = c.User?.Name ?? "Unknown",
                Comment = c.Comment,
                CreatedAt = c.CreatedAt
            }).ToList();

            return Ok(response);
        }

        // 3) PATCH /api/comments/{id}
        [HttpPatch("/api/comments/{id}")]
        public async Task<IActionResult> UpdateComment(int id, [FromBody] CommentUpdateDto dto)
        {
            var comment = await _context.TicketComments.FindAsync(id);
            if (comment == null)
                return NotFound(new { message = "Comment not found" });

            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            string userRole = User.FindFirstValue(ClaimTypes.Role)!;

            // Only comment author OR MANAGER can edit
            if (comment.UserId != userId && userRole != UserRole.MANAGER.ToString())
                return Forbidden("Only the comment author or a MANAGER can edit this comment.");

            comment.Comment = dto.Comment;
            await _context.SaveChangesAsync();

            return NoContent(); // Return 204 No Content
        }

        // 4) DELETE /api/comments/{id}
        [HttpDelete("/api/comments/{id}")]
        public async Task<IActionResult> DeleteComment(int id)
        {
            var comment = await _context.TicketComments.FindAsync(id);
            if (comment == null)
                return NotFound(new { message = "Comment not found" });

            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            string userRole = User.FindFirstValue(ClaimTypes.Role)!;

            // Only comment author OR MANAGER can delete
            if (comment.UserId != userId && userRole != UserRole.MANAGER.ToString())
                return Forbidden("Only the comment author or a MANAGER can delete this comment.");

            _context.TicketComments.Remove(comment);
            await _context.SaveChangesAsync();

            return NoContent(); // Return 204 No Content
        }

        private IActionResult Forbidden(string message)
        {
            return StatusCode(403, new { message });
        }
    }
}
