using TicketManagementAPI.Models;
using TicketManagementAPI.Models.DTOs;

namespace TicketManagementAPI.Services
{
    public interface ITicketService
    {
        Task<Ticket> CreateTicketAsync(CreateTicketDTO dto, int userId);
        Task<IEnumerable<Ticket>> GetTicketsAsync(int userId, string role);
        Task<Ticket?> GetTicketByIdAsync(int id);
        Task<bool> AssignTicketAsync(int ticketId, int? assigneeId, int changedById);
        Task<bool> UpdateStatusAsync(int ticketId, TicketStatus newStatus, int changedById);
        Task<bool> DeleteTicketAsync(int id);
    }
}
