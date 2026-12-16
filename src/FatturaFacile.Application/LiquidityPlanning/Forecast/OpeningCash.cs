// <copyright file="OpeningCash.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>The cash on the first day of the forecast.</summary>
/// <param name="Total">The total of the accounts.</param>
/// <param name="Accounts">The bank accounts and cash registers.</param>
public sealed record OpeningCash(decimal Total, IReadOnlyList<OpeningAccountDto> Accounts);
