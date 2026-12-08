// <copyright file="ListItalianVatGoodsMovementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Goods;

/// <summary>
/// Lists the movements of third-party goods in protocol order.
/// </summary>
/// <param name="ContactId">The owner of the goods.</param>
/// <param name="From">The first date.</param>
/// <param name="To">The last date.</param>
public sealed record ListItalianVatGoodsMovementsQuery(Guid? ContactId, DateOnly? From, DateOnly? To) : IQuery<IReadOnlyList<ItalianVatGoodsMovementDto>>;
