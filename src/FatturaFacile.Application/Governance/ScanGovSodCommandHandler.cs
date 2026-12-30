// <copyright file="ScanGovSodCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="ScanGovSodCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="sod">The segregation rules.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="violations">The violations.</param>
/// <param name="tenant">The active tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ScanGovSodCommandHandler(GovernanceAccess access, GovernanceSod sod, IRepository<TenantMembership> memberships, IRepository<GovSodViolation> violations, ITenantProvider tenant, IUnitOfWork unitOfWork) : IRequestHandler<ScanGovSodCommand, GovSodScanResultDto>
{
    /// <inheritdoc/>
    public Task<GovSodScanResultDto> Handle(ScanGovSodCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<GovSodScanResultDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var tenantId = tenant.TenantId ?? throw GovernanceErrors.Forbidden();
        var members = await memberships.ListAsync(m => m.TenantId == tenantId && m.SuspendedAt == null, cancellationToken).ConfigureAwait(false);
        var unresolved = await violations.ListAsync(v => v.Status != GovSodViolationStatuses.Resolved, cancellationToken).ConfigureAwait(false);
        var byUser = unresolved.ToLookup(v => v.UserId);
        foreach (var member in members)
        {
            var conflicts = await sod.ConflictsAsync(tenantId, member.Role, [.. member.Permissions], cancellationToken).ConfigureAwait(false);
            await sod.SyncRegisterAsync(tenantId, member.UserId, conflicts, [.. byUser[member.UserId]], cancellationToken).ConfigureAwait(false);
        }

        var active = members.Select(m => m.UserId).ToHashSet();
        foreach (var left in unresolved.Where(v => !active.Contains(v.UserId)))
        {
            sod.Resolve(left);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var open = await violations.CountAsync(v => v.Status == GovSodViolationStatuses.Open, cancellationToken).ConfigureAwait(false);
        var excepted = await violations.CountAsync(v => v.Status == GovSodViolationStatuses.Excepted, cancellationToken).ConfigureAwait(false);
        var resolved = await violations.CountAsync(v => v.Status == GovSodViolationStatuses.Resolved, cancellationToken).ConfigureAwait(false);
        return new GovSodScanResultDto(members.Count, open, excepted, resolved);
    }
}
