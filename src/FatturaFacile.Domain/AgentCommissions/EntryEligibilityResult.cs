// <copyright file="EntryEligibilityResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AgentCommissions;

/// <summary>
/// How much of a ledger entry the agent may be paid, given the state of its invoice.
/// </summary>
/// <param name="Credited">The part of the commission cancelled by credit notes.</param>
/// <param name="Effective">The commission after credit notes.</param>
/// <param name="Target">The part of the effective commission that is payable, rounded to cents.</param>
/// <param name="Delta">The change of the payable amount against the current one.</param>
/// <param name="Status">The status the entry gets.</param>
public readonly record struct EntryEligibilityResult(decimal Credited, decimal Effective, decimal Target, decimal Delta, string Status);
