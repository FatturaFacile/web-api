// <copyright file="StatutoryAccountBalance.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The postings of an account with what the reclassification needs to know about it.</summary>
/// <param name="AccountId">The account.</param>
/// <param name="Code">The account code.</param>
/// <param name="Name">The account name.</param>
/// <param name="Type">The account type.</param>
/// <param name="ReconciliationType">customer, supplier or bank.</param>
/// <param name="ReportingClass">The reporting class.</param>
/// <param name="StatutoryCode">The line set on the account, optionally "line|opposite line".</param>
/// <param name="Debit">The debit.</param>
/// <param name="Credit">The credit.</param>
public sealed record StatutoryAccountBalance(
    Guid AccountId,
    string Code,
    string Name,
    string Type,
    string? ReconciliationType,
    string? ReportingClass,
    string? StatutoryCode,
    decimal Debit,
    decimal Credit);
