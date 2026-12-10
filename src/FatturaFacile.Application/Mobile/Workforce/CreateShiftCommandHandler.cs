// <copyright file="CreateShiftCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Mobile.Workforce;

/// <summary>
/// Handles <see cref="CreateShiftCommand"/>: the employee must be a member of the company (422 "user_id") and the work site one of
/// its sites (422 "work_site_id").
/// </summary>
/// <param name="shifts">The shifts.</param>
/// <param name="sites">The work sites.</param>
/// <param name="memberships">The members of the companies.</param>
/// <param name="tenant">The current company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateShiftCommandHandler(
    IRepository<EmployeeShift> shifts,
    IRepository<WorkSite> sites,
    IRepository<TenantMembership> memberships,
    ITenantProvider tenant,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateShiftCommand, ShiftDto>
{
    /// <summary>The code of the problem of an employee that is not a member of the company.</summary>
    public const string UnknownUserCode = "user_not_found";

    /// <summary>The code of the problem of a work site the company does not have.</summary>
    public const string UnknownWorkSiteCode = "work_site_not_found";

    /// <inheritdoc/>
    public Task<ShiftDto> Handle(CreateShiftCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ShiftDto> HandleCoreAsync(CreateShiftCommand request, CancellationToken cancellationToken)
    {
        var userId = request.UserId!.Value;
        var tenantId = tenant.TenantId;
        if (!await memberships.AnyAsync(m => m.UserId == userId && m.TenantId == tenantId, cancellationToken).ConfigureAwait(false))
        {
            throw new FieldRuleViolationException(UnknownUserCode, "user_id", "The selected user id is invalid.");
        }

        WorkSite? site = null;
        if (request.WorkSiteId is { } siteId)
        {
            site = await sites.GetByIdAsync(siteId, cancellationToken).ConfigureAwait(false)
                ?? throw new FieldRuleViolationException(UnknownWorkSiteCode, "work_site_id", "The selected work site id is invalid.");
        }

        var shift = new EmployeeShift
        {
            UserId = userId,
            WorkSiteId = site?.Id,
            StartsAt = request.StartsAt!.Value,
            EndsAt = request.EndsAt!.Value,
            ShiftType = request.ShiftType ?? ShiftTypes.Regular,
            Notes = request.Notes,
        };
        await shifts.AddAsync(shift, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ShiftDto.From(shift, site);
    }
}
