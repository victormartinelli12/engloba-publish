using EnglobaSystem.Shared.Enums;

namespace EnglobaSystem.Shared.DTOs.Request;

public record CreateMemberRequest(
    string FirstName, 
    string LastName, 
    EDegree Degree, 
    string PhoneNumber, 
    string Document, 
    DateTime BirthDate
);