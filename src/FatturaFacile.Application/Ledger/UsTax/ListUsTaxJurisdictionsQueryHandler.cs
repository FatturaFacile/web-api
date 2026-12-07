// <copyright file="ListUsTaxJurisdictionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Handles <see cref="ListUsTaxJurisdictionsQuery"/>: needs accounting access (Laravel policy "viewRegisters").
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="jurisdictions">The jurisdiction repository.</param>
/// <param name="rates">The rate repository.</param>
public sealed class ListUsTaxJurisdictionsQueryHandler(LedgerAccountingAccess access, IRepository<UsTaxJurisdiction> jurisdictions, IRepository<UsTaxRate> rates)
    : IRequestHandler<ListUsTaxJurisdictionsQuery, IReadOnlyList<UsTaxJurisdictionDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<UsTaxJurisdictionDto>> Handle(ListUsTaxJurisdictionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<UsTaxJurisdictionDto>> HandleCoreAsync(ListUsTaxJurisdictionsQuery request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var state = string.IsNullOrWhiteSpace(request.State) ? null : request.State.Trim().ToUpperInvariant();
        var rows = await jurisdictions.ListAsync(j => state == null || j.State == state, cancellationToken).ConfigureAwait(false);
        var allRates = await rates.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows
                .OrderBy(j => j.State, StringComparer.Ordinal)
                .ThenBy(j => j.Code, StringComparer.Ordinal)
                .Select(j => UsTaxJurisdictionDto.From(j, allRates.Where(r => r.JurisdictionId == j.Id))),
        ];
    }
}
