using System.ComponentModel.DataAnnotations;

namespace TicketManagementAPI.Models.DTOs
{
    public class CreateTicketDTO
    {
        [Required]
        [MinLength(5)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MinLength(10)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public TicketPriority Priority { get; set; } = TicketPriority.MEDIUM;
    }

    public class TicketDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public int CreatedById { get; set; }
        public string CreatedByName { get; set; } = string.Empty;
        public int? AssignedToId { get; set; }
        public string? AssignedToName { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class AssignTicketDTO
    {
        public int? AssignedToId { get; set; }
    }

    public class UpdateTicketStatusDTO
    {
        [Required]
        public TicketStatus Status { get; set; }
    }
}
