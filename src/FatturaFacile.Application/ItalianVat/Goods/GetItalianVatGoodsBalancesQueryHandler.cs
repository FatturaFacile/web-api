// <copyright file="GetItalianVatGoodsBalancesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Goods;

/// <summary>
/// Handles <see cref="GetItalianVatGoodsBalancesQuery"/>.
/// </summary>
/// <param name="movements">The movement repository.</param>
public sealed class GetItalianVatGoodsBalancesQueryHandler(IRepository<ItalianVatGoodsMovement> movements)
    : IRequestHandler<GetItalianVatGoodsBalancesQuery, IReadOnlyList<ItalianVatGoodsBalanceDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ItalianVatGoodsBalanceDto>> Handle(GetItalianVatGoodsBalancesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ItalianVatGoodsBalanceDto>> HandleCoreAsync(GetItalianVatGoodsBalancesQuery query, CancellationToken cancellationToken)
    {
        var contactId = query.ContactId;
        var asOf = query.AsOf ?? DateOnly.MaxValue;
        var found = await movements.ListAsync(
            m => (contactId == null || m.ContactId == contactId) && m.MovementDate <= asOf,
            cancellationToken).ConfigureAwait(false);
        return ItalianVatGoodsStock.Balances(found);
    }
}
