// <copyright file="SaveResourceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Resources;

/// <summary>Handles <see cref="SaveResourceCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="resources">The resources.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="tenants">The tenant.</param>
/// <param name="users">The users.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveResourceCommandHandler(
    PrjAccess access,
    IRepository<PrjResource> resources,
    IRepository<TenantMembership> memberships,
    ITenantProvider tenants,
    IUserDirectory users,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<SaveResourceCommand, PersonResourceDto>
{
    /// <inheritdoc/>
    public Task<PersonResourceDto> Handle(SaveResourceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PersonResourceDto> HandleCoreAsync(SaveResourceCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var userId = request.UserId;
        if (tenants.TenantId is not { } tenantId
            || !await memberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false))
        {
            throw PrjErrors.ResourcePersonNotFound();
        }

        var found = await resources.ListAsync(r => r.UserId == userId, cancellationToken).ConfigureAwait(false);
        var resource = found.Count > 0 ? found[0] : new PrjResource { UserId = userId };
        var name = request.Name.Value;
        if (string.IsNullOrWhiteSpace(name))
        {
            name = resource.Name.Length > 0 ? resource.Name : (await users.FindAsync(userId, cancellationToken).ConfigureAwait(false))?.Name;
        }

        resource.Name = name ?? string.Empty;
        resource.InternalHourlyCost = Math.Round(request.InternalHourlyCost.Value!.Value, 2, MidpointRounding.AwayFromZero);
        resource.BillingHourlyRate = Math.Round(request.BillingHourlyRate.Value!.Value, 2, MidpointRounding.AwayFromZero);
        resource.WeeklyCapacityHours = request.WeeklyCapacityHours.Value ?? resource.WeeklyCapacityHours;
        resource.IsActive = request.IsActive.Value ?? true;
        if (found.Count == 0)
        {
            await resources.AddAsync(resource, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            resources.Update(resource);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<PersonResourceDto>(resource);
    }
}
