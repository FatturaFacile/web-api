// <copyright file="ListWithholdingTaxTariffsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="ListWithholdingTaxTariffsQuery"/>.</summary>
/// <param name="tariffs">The tariff rows.</param>
public sealed class ListWithholdingTaxTariffsQueryHandler(IRepository<PayrollWithholdingTaxTariffRecord> tariffs)
    : IRequestHandler<ListWithholdingTaxTariffsQuery, IReadOnlyList<PayrollTariffSummaryDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PayrollTariffSummaryDto>> Handle(ListWithholdingTaxTariffsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<PayrollTariffSummaryDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await tariffs.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows
                .GroupBy(r => (r.Canton, r.ValidFrom))
                .Select(g => new PayrollTariffSummaryDto(g.Key.Canton, g.Key.ValidFrom, g.Select(r => r.TariffCode).Distinct(StringComparer.Ordinal).Count(), g.Count()))
                .OrderBy(s => s.Canton, StringComparer.Ordinal)
                .ThenByDescending(s => s.ValidFrom),
        ];
    }
}
