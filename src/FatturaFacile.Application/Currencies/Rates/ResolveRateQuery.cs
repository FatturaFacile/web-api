// <copyright file="ResolveRateQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Currencies.Rates;

/// <summary>Asks the rate that applies on a day.</summary>
/// <param name="Base">The source currency.</param>
/// <param name="Quote">The target currency.</param>
/// <param name="Date">The day, Y-m-d.</param>
/// <param name="RateType">The kind, "mid" when omitted.</param>
/// <param name="ContractReference">The contract.</param>
public sealed record ResolveRateQuery(string? Base, string? Quote, string? Date, string? RateType, string? ContractReference) : IQuery<ResolvedRateDto>;
