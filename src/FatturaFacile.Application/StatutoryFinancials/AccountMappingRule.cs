// <copyright file="AccountMappingRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Sends the accounts with a code prefix to a statement line (reference data).</summary>
/// <param name="Family">IT or CH.</param>
/// <param name="CodePrefix">The first characters of the account code.</param>
/// <param name="LineCode">The line.</param>
/// <param name="AltLineCode">The line used when the balance is on the opposite side.</param>
/// <param name="Priority">The priority between rules of the same prefix length.</param>
public sealed record AccountMappingRule(string Family, string CodePrefix, string LineCode, string? AltLineCode, int Priority);
