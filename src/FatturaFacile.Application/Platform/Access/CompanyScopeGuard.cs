// <copyright file="CompanyScopeGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Platform.Access;

/// <summary>
/// Default <see cref="ICompanyScopeGuard"/>, ported from Laravel "Modules\Platform\Identity\Http\Middleware\EnsureCompanyAccess".
/// </summary>
/// <remarks>
/// A request naming a company is refused with 403 "company_access_revoked" when the member holds role assignments
/// limited to companies, none of them is that company and none covers the whole tenant. Members without scoped
/// assignments keep the access their membership gives.
/// </remarks>
/// <param name="roleAssignments">The role assignments.</param>
public sealed class CompanyScopeGuard(IRepository<RoleAssignment> roleAssignments) : ICompanyScopeGuard
{
    /// <inheritdoc/>
    public async Task<(Guid? ActiveCompanyId, IReadOnlyList<Guid>? AllowedCompanyIds)> EvaluateAsync(
        Guid userId,
        Guid tenantId,
        string? requestedCompanyId,
        CancellationToken cancellationToken = default)
    {
        var raw = RequestContextValues.NormalizeNullish(requestedCompanyId);
        Guid? requested = null;
        if (raw is not null)
        {
            requested = Guid.TryParse(raw, out var companyId)
                ? companyId
                : throw new BadRequestException(AccessCodes.InvalidCompanyId, "The company identifier is not valid.", RequestContextValues.Parameter("company_id", raw));
        }

        var assignments = await roleAssignments
            .ListAsync(a => a.UserId == userId && a.TenantId == tenantId, cancellationToken)
            .ConfigureAwait(false);
        var scoped = assignments.Where(a => a.CompanyId is not null).Select(a => a.CompanyId!.Value).Distinct().ToList();
        var limited = scoped.Count > 0 && !assignments.Any(a => a.CompanyId is null);
        IReadOnlyList<Guid>? allowed = limited ? scoped.AsReadOnly() : null;

        return requested is not null && limited && !scoped.Contains(requested.Value)
            ? throw new ForbiddenAccessException(AccessCodes.CompanyAccessRevoked, "You no longer have access to this company.")
            : (requested, allowed);
    }
}
