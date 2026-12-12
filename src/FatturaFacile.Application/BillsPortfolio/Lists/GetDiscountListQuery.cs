// <copyright file="GetDiscountListQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>Shows a list with its effects.</summary>
/// <param name="Id">The list.</param>
public sealed record GetDiscountListQuery(Guid Id) : IQuery<DiscountListDto>;
