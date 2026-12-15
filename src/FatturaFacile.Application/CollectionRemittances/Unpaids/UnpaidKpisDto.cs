// <copyright file="UnpaidKpisDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollectionRemittances.Unpaids;

/// <summary>The figures of the unpaids.</summary>
/// <param name="TotalUnpaidAmount">The amount returned.</param>
/// <param name="UnpaidCount">The number of returns.</param>
/// <param name="BankChargesIncurred">The bank charges.</param>
/// <param name="PenaltiesBilled">The expenses charged again.</param>
/// <param name="PenaltiesRecovered">The paid debit notes.</param>
/// <param name="HighRiskCustomers">The customers at high risk or blocked.</param>
public sealed record UnpaidKpisDto(decimal TotalUnpaidAmount, int UnpaidCount, decimal BankChargesIncurred, decimal PenaltiesBilled, decimal PenaltiesRecovered, int HighRiskCustomers);
