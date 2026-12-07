// <copyright file="ListInputTaxAdjustmentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;
using MediatR;

namespace FatturaFacile.Application.SwissVat.Adjustments;

/// <summary>
/// Handles <see cref="ListInputTaxAdjustmentsQuery"/>: the adjustments of the tenant, optionally of one year and one status,
/// ordered by effective date (newest first).
/// </summary>
/// <param name="adjustments">The adjustment repository.</param>
public sealed class ListInputTaxAdjustmentsQueryHandler(IRepository<SwissVatInputTaxAdjustment> adjustments)
    : IRequestHandler<ListInputTaxAdjustmentsQuery, IReadOnlyList<SwissVatAdjustmentDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<SwissVatAdjustmentDto>> Handle(ListInputTaxAdjustmentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<SwissVatAdjustmentDto>> HandleCoreAsync(ListInputTaxAdjustmentsQuery query, CancellationToken cancellationToken)
    {
        var rows = await adjustments.ListAsync(
            a => (query.Year == null || a.FiscalYear == query.Year) && (query.Status == null || a.Status == query.Status),
            cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(static a => a.EffectiveDate).ThenByDescending(static a => a.CreatedAt).Select(SwissVatAdjustmentDto.From)];
    }
}
