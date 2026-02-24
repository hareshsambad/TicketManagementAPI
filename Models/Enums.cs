namespace TicketManagementAPI.Models
{
    public enum UserRole
    {
        MANAGER,
        SUPPORT,
        USER
    }

    public enum TicketStatus
    {
        OPEN,
        IN_PROGRESS,
        RESOLVED,
        CLOSED
    }

    public enum TicketPriority
    {
        LOW,
        MEDIUM,
        HIGH
    }
}
