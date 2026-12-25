// <copyright file="ConsolidationOffset.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>An intragroup balance to remove.</summary>
/// <param name="Type">The type.</param>
/// <param name="TransactionId">The intercompany operation.</param>
/// <param name="Debit">The account to debit.</param>
/// <param name="Credit">The account to credit.</param>
/// <param name="Amount">The amount in the group currency.</param>
/// <param name="Description">The description.</param>
public sealed record ConsolidationOffset(string Type, Guid TransactionId, ConsolidationAccount Debit, ConsolidationAccount Credit, decimal Amount, string Description);
