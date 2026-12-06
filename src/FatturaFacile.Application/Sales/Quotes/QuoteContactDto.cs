// <copyright file="QuoteContactDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// The customer summary shown on a quote.
/// </summary>
/// <param name="Id">The contact identifier.</param>
/// <param name="Name">The company name, else the full name of the person.</param>
public sealed record QuoteContactDto(Guid Id, string Name);
