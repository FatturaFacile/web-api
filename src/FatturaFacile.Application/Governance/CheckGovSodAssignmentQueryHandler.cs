// <copyright file="CheckGovSodAssignmentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Governance;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="CheckGovSodAssignmentQuery"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="sod">The segregation rules.</param>
/// <param name="tenant">The active tenant.</param>
public sealed class CheckGovSodAssignmentQueryHandler(GovernanceAccess access, GovernanceSod sod, ITenantProvider tenant) : IRequestHandler<CheckGovSodAssignmentQuery, GovSodCheckResultDto>
{
    /// <inheritdoc/>
    public Task<GovSodCheckResultDto> Handle(CheckGovSodAssignmentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GovSodCheckResultDto> HandleCoreAsync(CheckGovSodAssignmentQuery request, CancellationToken cancellationToken)
    {
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var tenantId = tenant.TenantId ?? throw GovernanceErrors.Forbidden();
        var conflicts = await sod.ConflictsAsync(tenantId, request.Input.Role!, [.. request.Input.Permissions ?? []], cancellationToken).ConfigureAwait(false);
        var covered = Guid.TryParse(request.UserId, out var userId)
            ? await sod.ActiveExceptionsAsync(tenantId, userId, cancellationToken).ConfigureAwait(false)
            : new Dictionary<Guid, Guid>();
        List<GovSodConflictDto> items = [.. conflicts.Select(c => new GovSodConflictDto(c.Rule.Id, c.Rule.Code, c.Rule.Title, c.Rule.Severity, c.DutyA, c.DutyB, covered.ContainsKey(c.Rule.Id)))];
        return new GovSodCheckResultDto(items.Exists(c => string.Equals(c.Severity, GovSodSeverities.Block, StringComparison.Ordinal) && !c.Excepted), items);
    }
}
