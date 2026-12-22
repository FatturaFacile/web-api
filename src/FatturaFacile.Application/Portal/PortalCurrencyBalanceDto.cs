// <copyright file="PortalCurrencyBalanceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Portal;

/// <summary>
/// Open invoice balance grouped by currency on the portal dashboard.
/// </summary>
/// <param name="Currency">The ISO 4217 currency code.</param>
/// <param name="Amount">The total outstanding balance formatted with two decimal places.</param>
public sealed record PortalCurrencyBalanceDto(
    string Currency,
    string Amount);
