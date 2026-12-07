// <copyright file="ConsolidationFairValueInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// A fair value adjustment as it is sent with an acquisition; the fields are checked by the validator.
/// </summary>
/// <param name="AccountCode">The code of the adjusted account.</param>
/// <param name="AccountName">The name of the adjusted account.</param>
/// <param name="AccountType">The kind of account: asset or liability.</param>
/// <param name="Amount">The adjustment.</param>
/// <param name="UsefulLifeYears">The years over which the adjustment is released.</param>
public sealed record ConsolidationFairValueInput(string? AccountCode, string? AccountName, string? AccountType, decimal? Amount, int? UsefulLifeYears);
