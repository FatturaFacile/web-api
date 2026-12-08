// <copyright file="ListItalianVatGoodsMovementsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Goods;

/// <summary>
/// Handles <see cref="ListItalianVatGoodsMovementsQuery"/>.
/// </summary>
/// <param name="movements">The movement repository.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListItalianVatGoodsMovementsQueryHandler(IRepository<ItalianVatGoodsMovement> movements, IMapper mapper)
    : IRequestHandler<ListItalianVatGoodsMovementsQuery, IReadOnlyList<ItalianVatGoodsMovementDto>>
{
    private static readonly DateOnly DefaultFrom = new(2000, 1, 1);

    private static readonly DateOnly DefaultTo = new(2100, 12, 31);

    /// <inheritdoc/>
    public Task<IReadOnlyList<ItalianVatGoodsMovementDto>> Handle(ListItalianVatGoodsMovementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ItalianVatGoodsMovementDto>> HandleCoreAsync(ListItalianVatGoodsMovementsQuery query, CancellationToken cancellationToken)
    {
        var contactId = query.ContactId;
        var from = query.From ?? DefaultFrom;
        var to = query.To ?? DefaultTo;
        var found = await movements.ListAsync(
            m => (contactId == null || m.ContactId == contactId) && m.MovementDate >= from && m.MovementDate <= to,
            cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(m => m.Year).ThenBy(m => m.ProtocolNumber).Select(mapper.Map<ItalianVatGoodsMovementDto>)];
    }
}
