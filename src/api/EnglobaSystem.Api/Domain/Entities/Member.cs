using EnglobaSystem.Api.Domain.Abstractions;
using EnglobaSystem.Api.Domain.Enums;

namespace EnglobaSystem.Api.Domain.Entities;

public sealed class Member : Entity
{
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public EDegree Degree { get; private set; }
    public EMemberStatus Status { get; private set; } = EMemberStatus.Active;
    public string PhoneNumber { get; private set; } = string.Empty;
    public string Document { get; private set; } = string.Empty;
    public DateTime BirthDate { get; private set; }

    public static class Factory
    {
        public static Member Create(string firstName, string lastName, EDegree degree,
        string phoneNumber, string document, DateTime birthDate)
        {
            if (string.IsNullOrEmpty(firstName))
            {
                throw new DomainException("First name is required", new Error(
                    "MEMBER_FIRST_NAME_REQUIRED", "First name is required"
                ));
            }

            if (string.IsNullOrEmpty(lastName))
            {
                throw new DomainException("Last name is required", new Error(
                    "MEMBER_LAST_NAME_REQUIRED", "Last name is required"
                ));
            }

            if (string.IsNullOrEmpty(phoneNumber) || phoneNumber.Length > 11)
            {
                throw new DomainException("Phone number is required and must be 11 digits", new Error(
                    "MEMBER_PHONE_NUMBER_REQUIRED", "Phone number is required and must be 11 digits"
                ));
            }

            if (string.IsNullOrEmpty(document) || document.Length != 11)
            {
                throw new DomainException("Document is required and must be 11 digits", new Error(
                    "MEMBER_DOCUMENT_REQUIRED", "Document is required and must be 11 digits"
                ));
            }


            return new Member
            {
                FirstName = firstName,
                LastName = lastName,
                Degree = degree,
                PhoneNumber = phoneNumber,
                Document = document,
                BirthDate = birthDate,
            };
        }
    }

    public void UpdateStatus()
    {
        if (Status == EMemberStatus.Inactive)
        {
            throw new DomainException("Member is inactive", new Error(
                "MEMBER_INACTIVE", "Member is inactive"
            ));
        }

        Status = EMemberStatus.Inactive;
        SetUpdatedAt();
    }

    public void UpdateDegree(EDegree degree)
    {
        if (degree == Degree)
        {
            throw new DomainException("Degree is the same as the current degree", new Error(
                "MEMBER_DEGREE_SAME", "Degree is the same as the current degree"
            ));
        }

        Degree = degree;
        SetUpdatedAt();
    }
}