// <copyright file="StatementCreditDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// The credit summary of a statement.
/// </summary>
/// <param name="GrantedLimit">The granted limit.</param>
/// <param name="TotalExposure">The total exposure.</param>
/// <param name="AvailableCredit">The credit left.</param>
public sealed record StatementCreditDto(
    string? GrantedLimit,
    [property: FixedScaleDecimal(2)] decimal TotalExposure,
    string? AvailableCredit);
