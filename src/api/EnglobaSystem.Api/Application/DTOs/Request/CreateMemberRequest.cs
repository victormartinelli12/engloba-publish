using EnglobaSystem.Api.Domain.Enums;

namespace EnglobaSystem.Api.Application.DTOs.Request;

public record CreateMemberRequest(
    string FirstName, 
    string LastName, 
    EDegree Degree, 
    string PhoneNumber, 
    string Document, 
    DateTime BirthDate
);