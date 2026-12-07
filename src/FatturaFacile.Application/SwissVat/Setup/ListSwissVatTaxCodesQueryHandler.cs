// <copyright file="ListSwissVatTaxCodesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;
using MediatR;

namespace FatturaFacile.Application.SwissVat.Setup;

/// <summary>
/// Handles <see cref="ListSwissVatTaxCodesQuery"/>: the tax codes ordered by code and start day (the repository already limits
/// the rows to the tenant and the shared ones).
/// </summary>
/// <param name="codes">The tax code repository.</param>
public sealed class ListSwissVatTaxCodesQueryHandler(IRepository<SwissVatTaxCode> codes)
    : IRequestHandler<ListSwissVatTaxCodesQuery, IReadOnlyList<SwissVatTaxCodeDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<SwissVatTaxCodeDto>> Handle(ListSwissVatTaxCodesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<SwissVatTaxCodeDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await codes.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(static c => c.Code, StringComparer.Ordinal).ThenBy(static c => c.EffectiveFrom).Select(SwissVatTaxCodeDto.From)];
    }
}
