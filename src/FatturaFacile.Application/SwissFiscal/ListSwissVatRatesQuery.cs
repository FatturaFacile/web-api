// <copyright file="ListSwissVatRatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SwissFiscal;

/// <summary>
/// Lists the Swiss VAT rates in force since 1 January 2024.
/// </summary>
public sealed record ListSwissVatRatesQuery : IRequest<IReadOnlyList<SwissVatRateDto>>;
