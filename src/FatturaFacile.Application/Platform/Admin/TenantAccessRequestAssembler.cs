// <copyright file="TenantAccessRequestAssembler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Builds <see cref="TenantAccessRequestDto"/> rows: joins the requester and the company the request points to.
/// </summary>
/// <param name="tenants">The tenant repository.</param>
/// <param name="directory">The platform directory.</param>
public sealed class TenantAccessRequestAssembler(IRepository<Tenant> tenants, IPlatformAdminDirectory directory)
{
    /// <summary>
    /// Assembles the DTOs of access requests, in the same order.
    /// </summary>
    /// <param name="requests">The requests.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTOs.</returns>
    public Task<IReadOnlyList<TenantAccessRequestDto>> AssembleAsync(IReadOnlyList<TenantAccessRequest> requests, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(requests);
        return AssembleCoreAsync(requests, cancellationToken);
    }

    private async Task<IReadOnlyList<TenantAccessRequestDto>> AssembleCoreAsync(IReadOnlyList<TenantAccessRequest> requests, CancellationToken cancellationToken)
    {
        if (requests.Count == 0)
        {
            return [];
        }

        var userIds = requests.Select(r => r.UserId).Distinct().ToList();
        var tenantIds = requests.Where(r => r.TenantId is not null).Select(r => r.TenantId!.Value).Distinct().ToList();
        var accounts = (await directory.ListUsersAsync(userIds, cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id);
        var companies = tenantIds.Count == 0
            ? []
            : (await tenants.ListAsync(t => tenantIds.Contains(t.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(t => t.Id);

        return
        [
            .. requests.Select(r => new TenantAccessRequestDto
            {
                Id = r.Id,
                Status = r.Status,
                RequestedCompanyName = r.RequestedCompanyName,
                RequestedTaxId = r.RequestedTaxId,
                RequestedCountry = r.RequestedCountry,
                Tenant = r.TenantId is { } tenantId && companies.TryGetValue(tenantId, out var company)
                    ? new TenantAccessRequestTenantDto(company.Id, company.Name)
                    : null,
                User = accounts.TryGetValue(r.UserId, out var account)
                    ? new TenantAccessRequestUserDto(account.Id, account.Name, account.Email, account.EmailVerifiedAt)
                    : null,
                DecidedBy = r.DecidedBy,
                DecidedAt = r.DecidedAt,
                RejectionReason = r.RejectionReason,
                CreatedAt = r.CreatedAt,
            }),
        ];
    }
}
