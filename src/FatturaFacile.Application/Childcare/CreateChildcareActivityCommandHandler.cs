// <copyright file="CreateChildcareActivityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Creates an activity.</summary>
/// <param name="gate">The access gate.</param>
/// <param name="activities">The activities.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateChildcareActivityCommandHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareActivity> activities,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<CreateChildcareActivityCommand, ChildcareActivityDto>
{
    /// <inheritdoc/>
    public Task<ChildcareActivityDto> Handle(CreateChildcareActivityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChildcareActivityDto> HandleCoreAsync(CreateChildcareActivityCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireRecordsAsync(cancellationToken).ConfigureAwait(false);
        _ = ChildcareClock.TryParseTime(request.StartsAt, out var startsAt);
        _ = ChildcareClock.TryParseTime(request.EndsAt, out var endsAt);
        var activity = new ChildcareActivity
        {
            Name = request.Name!.Trim(),
            Weekday = request.Weekday!.Value,
            StartsAt = startsAt,
            EndsAt = endsAt,
            Capacity = request.Capacity ?? 0,
            MonthlyFee = request.MonthlyFee ?? 0m,
            TaxRate = request.TaxRate ?? 0m,
        };
        await activities.AddAsync(activity, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ChildcareActivityDto>(activity) with { Enrolments = [] };
    }
}
