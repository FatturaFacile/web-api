// <copyright file="ListVatCodeOptionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>Handles <see cref="ListVatCodeOptionsQuery"/>.</summary>
/// <param name="codes">The VAT codes.</param>
public sealed class ListVatCodeOptionsQueryHandler(IRepository<LedgerVatCode> codes) : IRequestHandler<ListVatCodeOptionsQuery, IReadOnlyList<VatCodeOptionDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<VatCodeOptionDto>> Handle(ListVatCodeOptionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<VatCodeOptionDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var usable = await codes.ListAsync(c => c.IsActive, cancellationToken).ConfigureAwait(false);
        return [.. usable.OrderBy(c => c.Code, StringComparer.Ordinal).Select(c => new VatCodeOptionDto(c.Id, c.Code, c.Description, c.Rate))];
    }
}
