// <copyright file="ListSwissVatReturnsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// Lists the Swiss VAT returns ("GET /api/v1/swiss-vat/returns").
/// </summary>
/// <param name="Year">Only the returns of this fiscal year.</param>
public sealed record ListSwissVatReturnsQuery(int? Year = null) : IQuery<IReadOnlyList<SwissVatDeclarationDto>>;
