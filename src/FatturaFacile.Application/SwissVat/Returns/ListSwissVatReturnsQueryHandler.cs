// <copyright file="ListSwissVatReturnsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;
using MediatR;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// Handles <see cref="ListSwissVatReturnsQuery"/>: the latest period first.
/// </summary>
/// <param name="returns">The return repository.</param>
public sealed class ListSwissVatReturnsQueryHandler(IRepository<SwissVatReturn> returns)
    : IRequestHandler<ListSwissVatReturnsQuery, IReadOnlyList<SwissVatDeclarationDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<SwissVatDeclarationDto>> Handle(ListSwissVatReturnsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<SwissVatDeclarationDto>> HandleCoreAsync(ListSwissVatReturnsQuery query, CancellationToken cancellationToken)
    {
        var rows = await returns.ListAsync(r => query.Year == null || r.FiscalYear == query.Year, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(static r => r.FiscalYear).ThenByDescending(static r => r.PeriodFrom).Select(SwissVatDeclarationDto.From)];
    }
}
