// <copyright file="GetAeoDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.BondedWarehouses;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Handles <see cref="GetAeoDashboardQuery"/>.
/// </summary>
/// <param name="audits">The audit log.</param>
/// <param name="authorizations">The authorizations.</param>
/// <param name="clock">The clock.</param>
public sealed class GetAeoDashboardQueryHandler(
    IRepository<AeoComplianceAudit> audits,
    IRepository<CustomsWarehouseAuthorization> authorizations,
    IDateTimeProvider clock)
    : IRequestHandler<GetAeoDashboardQuery, AeoDashboardDto>
{
    /// <inheritdoc/>
    public async Task<AeoDashboardDto> Handle(GetAeoDashboardQuery request, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var since = today.AddDays(-AeoScore.WindowDays);
        var recent = await audits.ListAsync(a => a.AuditDate >= since, cancellationToken).ConfigureAwait(false);
        var certified = await authorizations.ListAsync(a => a.AeoStatus != BondedWarehouseVocabulary.AeoNone, cancellationToken).ConfigureAwait(false);
        int Count(string status) => recent.Count(a => string.Equals(a.DiscrepancyStatus, status, StringComparison.Ordinal));
        return new AeoDashboardDto(
            AeoScore.Of(recent),
            recent.Count,
            Count(BondedWarehouseVocabulary.DiscrepancyMatched),
            Count(BondedWarehouseVocabulary.DiscrepancyMinor),
            Count(BondedWarehouseVocabulary.DiscrepancyCritical),
            certified.OrderBy(a => a.AuthorizationCode, StringComparer.Ordinal)
                .Select(a => new AeoCertifiedAuthorizationDto(
                    a.Id,
                    a.AuthorizationCode,
                    a.AeoStatus,
                    a.AeoCertificateNumber,
                    a.AeoNextAuditDate,
                    a.AeoNextAuditDate < today))
                .ToList());
    }
}
