// <copyright file="GetItalianVatGoodsBalancesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Goods;

/// <summary>
/// Reads the goods still held for third parties.
/// </summary>
/// <param name="ContactId">The owner of the goods.</param>
/// <param name="From">Validated like in the list; not used.</param>
/// <param name="To">Validated against <paramref name="From"/>; not used.</param>
/// <param name="AsOf">The date; every movement when not given.</param>
public sealed record GetItalianVatGoodsBalancesQuery(Guid? ContactId, DateOnly? From, DateOnly? To, DateOnly? AsOf) : IQuery<IReadOnlyList<ItalianVatGoodsBalanceDto>>;
