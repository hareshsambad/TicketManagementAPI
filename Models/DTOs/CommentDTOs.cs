using System.ComponentModel.DataAnnotations;

namespace TicketManagementAPI.Models.DTOs
{
    public class CommentCreateDto
    {
        [Required(ErrorMessage = "Comment text is required")]
        public string Comment { get; set; } = string.Empty;
    }

    public class CommentUpdateDto
    {
        [Required(ErrorMessage = "Comment text is required")]
        public string Comment { get; set; } = string.Empty;
    }

    public class CommentResponseDto
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Comment { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
