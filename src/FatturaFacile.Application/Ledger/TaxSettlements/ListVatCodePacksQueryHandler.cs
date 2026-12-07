// <copyright file="ListVatCodePacksQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// Handles <see cref="ListVatCodePacksQuery"/>: needs accounting access (Laravel policy "viewRegisters").
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="codes">The VAT code repository.</param>
public sealed class ListVatCodePacksQueryHandler(LedgerAccountingAccess access, IRepository<LedgerVatCode> codes)
    : IRequestHandler<ListVatCodePacksQuery, IReadOnlyList<VatCodePackDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<VatCodePackDto>> Handle(ListVatCodePacksQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<VatCodePackDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var have = (await codes.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).Select(c => c.Code).ToHashSet(StringComparer.Ordinal);
        return
        [
            .. VatCodePackCatalog.All.Select(pack =>
            {
                var imported = pack.Codes.Count(c => have.Contains(c.Code));
                return new VatCodePackDto(pack.Country, pack.Name, pack.Codes.Count, imported, imported == pack.Codes.Count);
            }),
        ];
    }
}
