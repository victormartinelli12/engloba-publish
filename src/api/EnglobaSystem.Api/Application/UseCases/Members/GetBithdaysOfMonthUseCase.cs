using EnglobaSystem.Api.Application.DTOs.Response;
using EnglobaSystem.Api.Application.Exceptions;
using EnglobaSystem.Api.Application.Mappers;
using EnglobaSystem.Api.Domain.Abstractions;
using EnglobaSystem.Api.Domain.Out;
using Microsoft.EntityFrameworkCore;

namespace EnglobaSystem.Api.Application.UseCases.Members;

public sealed class GetBirthdaysOfMonthUseCase(IUnitOfWork uow)
{
    public async Task<List<MemberResponse>> ExecuteAsync(int month)
    {
        if (month < 1 || month > 12)
            throw new AppException("Invalid month", new Error(
                "INVALID_MONTH_QUERY", "Invalid month."
            ));

        var query = await uow.Members
            .GetBirthsOfMonthAsync(month);

        return query
            .Select(x => x.ToResponse())
            .ToList();
    }
}