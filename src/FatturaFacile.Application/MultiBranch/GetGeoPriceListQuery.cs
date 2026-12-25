// <copyright file="GetGeoPriceListQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>A geographic price list with its item prices.</summary>
/// <param name="Id">The list.</param>
public sealed record GetGeoPriceListQuery(Guid Id) : IQuery<GeoPriceListDto>;
