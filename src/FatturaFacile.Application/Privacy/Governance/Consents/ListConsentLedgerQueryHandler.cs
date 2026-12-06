// <copyright file="ListConsentLedgerQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Governance.Consents;

/// <summary>
/// Handles <see cref="ListConsentLedgerQuery"/>.
/// </summary>
/// <param name="entries">The ledger repository.</param>
/// <param name="hasher">The identifier hasher.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListConsentLedgerQueryHandler(
    IRepository<ConsentLedgerEntry> entries,
    IConsentIdentifierHasher hasher,
    ITenantProvider tenantProvider,
    IGridQuery gridQuery,
    IMapper mapper)
    : IRequestHandler<ListConsentLedgerQuery, GridResult<ConsentLedgerEntryDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ConsentLedgerEntryDto>> Handle(ListConsentLedgerQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ConsentLedgerEntryDto>> HandleCoreAsync(ListConsentLedgerQuery request, CancellationToken cancellationToken)
    {
        var query = entries.Query();
        if (!string.IsNullOrWhiteSpace(request.SubjectIdentifier))
        {
            var hash = hasher.Hash(tenantProvider.TenantId ?? Guid.Empty, request.SubjectIdentifier);
            query = query.Where(e => e.SubjectIdentifierHash == hash);
        }

        if (!string.IsNullOrWhiteSpace(request.SubjectEntityId))
        {
            query = query.Where(e => e.SubjectEntityId == request.SubjectEntityId);
        }

        if (!string.IsNullOrWhiteSpace(request.PurposeCode))
        {
            query = query.Where(e => e.PurposeCode == request.PurposeCode);
        }

        if (!string.IsNullOrWhiteSpace(request.PolicyVersion))
        {
            query = query.Where(e => e.PolicyVersion == request.PolicyVersion);
        }

        if (!string.IsNullOrWhiteSpace(request.ConsentGranted))
        {
            var granted = string.Equals(request.ConsentGranted, "1", StringComparison.Ordinal) || string.Equals(request.ConsentGranted, "true", StringComparison.OrdinalIgnoreCase);
            query = query.Where(e => e.ConsentGranted == granted);
        }

        var result = await gridQuery.ExecuteAsync(query.OrderByDescending(e => e.Sequence), ConsentLedgerListing.Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<ConsentLedgerEntryDto>);
    }
}
