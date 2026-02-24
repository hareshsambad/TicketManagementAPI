using Microsoft.EntityFrameworkCore;
using TicketManagementAPI.Data;
using TicketManagementAPI.Models;
using TicketManagementAPI.Models.DTOs;

namespace TicketManagementAPI.Services
{
    public class TicketService : ITicketService
    {
        private readonly ApplicationDbContext _context;

        public TicketService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Ticket> CreateTicketAsync(CreateTicketDTO dto, int userId)
        {
            var ticket = new Ticket
            {
                Title = dto.Title,
                Description = dto.Description,
                Priority = dto.Priority,
                Status = TicketStatus.OPEN,
                CreatedById = userId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            return ticket;
        }

        public async Task<IEnumerable<Ticket>> GetTicketsAsync(int userId, string role)
        {
            IQueryable<Ticket> query = _context.Tickets
                .Include(t => t.CreatedBy)
                .Include(t => t.AssignedTo);

            if (role == "MANAGER")
            {
            }
            else if (role == "SUPPORT")
            {
                query = query.Where(t => t.AssignedToId == userId);
            }
            else
            {
                query = query.Where(t => t.CreatedById == userId);
            }

            return await query.ToListAsync();
        }

        public async Task<Ticket?> GetTicketByIdAsync(int id)
        {
            return await _context.Tickets
                .Include(t => t.CreatedBy)
                .Include(t => t.AssignedTo)
                .Include(t => t.Comments)
                .Include(t => t.StatusLogs)
                    .ThenInclude(sl => sl.ChangedBy)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<bool> AssignTicketAsync(int ticketId, int? assigneeId, int changedById)
        {
            var ticket = await _context.Tickets.FindAsync(ticketId);
            if (ticket == null) return false;

            if (assigneeId.HasValue)
            {
                var user = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == assigneeId);
                if (user == null)
                {
                    throw new ArgumentException("Assigned user does not exist.");
                }
                if (user.Role?.Name == "USER")
                {
                    throw new ArgumentException("Cannot assign ticket to a user with USER role.");
                }
            }

            ticket.AssignedToId = assigneeId;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateStatusAsync(int ticketId, TicketStatus newStatus, int changedById)
        {
            var ticket = await _context.Tickets.FindAsync(ticketId);
            if (ticket == null) return false;

            if (!IsValidTransition(ticket.Status, newStatus))
            {
                throw new ArgumentException($"Invalid status transition from {ticket.Status} to {newStatus}.");
            }

            var oldStatus = ticket.Status;
            ticket.Status = newStatus;

            var log = new TicketStatusLog
            {
                TicketId = ticket.Id,
                OldStatus = oldStatus,
                NewStatus = newStatus,
                ChangedById = changedById,
                ChangedAt = DateTime.UtcNow
            };

            _context.TicketStatusLogs.Add(log);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteTicketAsync(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null) return false;

            _context.Tickets.Remove(ticket);
            await _context.SaveChangesAsync();
            return true;
        }

        private bool IsValidTransition(TicketStatus current, TicketStatus next)
        {
            if (current == next) return true;
            
            return current switch
            {
                TicketStatus.OPEN => next == TicketStatus.IN_PROGRESS,
                TicketStatus.IN_PROGRESS => next == TicketStatus.RESOLVED,
                TicketStatus.RESOLVED => next == TicketStatus.CLOSED,
                TicketStatus.CLOSED => false,
                _ => false
            };
        }
    }
}
