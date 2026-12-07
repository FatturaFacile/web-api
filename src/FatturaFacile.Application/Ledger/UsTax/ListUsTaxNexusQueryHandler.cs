// <copyright file="ListUsTaxNexusQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Handles <see cref="ListUsTaxNexusQuery"/>: needs accounting access (Laravel policy "viewRegisters").
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="nexuses">The nexus repository.</param>
public sealed class ListUsTaxNexusQueryHandler(LedgerAccountingAccess access, IRepository<UsTaxNexus> nexuses)
    : IRequestHandler<ListUsTaxNexusQuery, IReadOnlyList<UsTaxNexusDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<UsTaxNexusDto>> Handle(ListUsTaxNexusQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<UsTaxNexusDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var rows = await nexuses.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(n => n.State, StringComparer.Ordinal).ThenBy(n => n.EstablishedOn).Select(UsTaxNexusDto.From)];
    }
}
