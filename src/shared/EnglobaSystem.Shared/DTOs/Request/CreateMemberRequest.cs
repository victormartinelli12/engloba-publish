using EnglobaSystem.Shared.Enums;

namespace EnglobaSystem.Shared.DTOs.Request;

public class CreateMemberRequest 
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public EDegree Degree { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public string Document { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; } = DateTime.Today.AddYears(-20);
}