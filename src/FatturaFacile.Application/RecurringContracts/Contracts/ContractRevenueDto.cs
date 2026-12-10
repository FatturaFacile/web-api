// <copyright file="ContractRevenueDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.RecurringContracts.Contracts;

/// <summary>
/// A revenue figure in each currency.
/// </summary>
/// <param name="Chf">The amount in Swiss francs, with four decimals.</param>
/// <param name="Eur">The amount in euros, with four decimals.</param>
public sealed record ContractRevenueDto(
    [property: JsonPropertyName("CHF")] string Chf,
    [property: JsonPropertyName("EUR")] string Eur);
