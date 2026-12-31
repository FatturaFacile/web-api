// <copyright file="CreateChildcareStaffShiftCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Records a shift.</summary>
/// <param name="gate">The access gate.</param>
/// <param name="shifts">The staff shifts.</param>
/// <param name="groups">The groups.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="tenants">The current tenant.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateChildcareStaffShiftCommandHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareStaffShift> shifts,
    IRepository<ChildcareGroup> groups,
    IRepository<TenantMembership> memberships,
    ITenantProvider tenants,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<CreateChildcareStaffShiftCommand, ChildcareStaffShiftDto>
{
    /// <inheritdoc/>
    public Task<ChildcareStaffShiftDto> Handle(CreateChildcareStaffShiftCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChildcareStaffShiftDto> HandleCoreAsync(CreateChildcareStaffShiftCommand request, CancellationToken cancellationToken)
    {
        var userId = request.UserId!.Value;
        if (userId == currentUser.UserId)
        {
            await gate.RequireCareAsync(cancellationToken).ConfigureAwait(false);
        }
        else
        {
            await gate.RequireRecordsAsync(cancellationToken).ConfigureAwait(false);
        }

        var tenantId = tenants.TenantId;
        if (!await memberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false))
        {
            throw ChildcareErrors.UnknownReference("user_id");
        }

        if (request.GroupId is { } group && !await groups.AnyAsync(g => g.Id == group, cancellationToken).ConfigureAwait(false))
        {
            throw ChildcareErrors.UnknownReference("group_id");
        }

        _ = ChildcareClock.TryParseTime(request.StartsAt, out var startsAt);
        _ = ChildcareClock.TryParseTime(request.EndsAt, out var endsAt);
        var shift = new ChildcareStaffShift
        {
            UserId = userId,
            GroupId = request.GroupId,
            Date = request.Date!.Value,
            StartsAt = startsAt,
            EndsAt = endsAt,
            BreakMinutes = request.BreakMinutes ?? 0,
        };
        await shifts.AddAsync(shift, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ChildcareStaffShiftDto>(shift);
    }
}
