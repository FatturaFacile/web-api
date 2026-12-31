// <copyright file="StatutoryPosting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>A posted journal line.</summary>
/// <param name="EntryId">The journal entry.</param>
/// <param name="PostingDate">The posting date.</param>
/// <param name="IsClosing">Whether the entry is a year-end closing.</param>
/// <param name="AccountId">The account.</param>
/// <param name="Code">The account code.</param>
/// <param name="Name">The account name.</param>
/// <param name="Type">The account type.</param>
/// <param name="ReconciliationType">The reconciliation type.</param>
/// <param name="ReportingClass">The reporting class.</param>
/// <param name="StatutoryCode">The statutory code.</param>
/// <param name="FunctionalDebit">The debit in the company currency.</param>
/// <param name="Debit">The debit.</param>
/// <param name="FunctionalCredit">The credit in the company currency.</param>
/// <param name="Credit">The credit.</param>
public sealed record StatutoryPosting(
    Guid EntryId,
    DateOnly PostingDate,
    bool IsClosing,
    Guid AccountId,
    string Code,
    string Name,
    string Type,
    string? ReconciliationType,
    string? ReportingClass,
    string? StatutoryCode,
    decimal? FunctionalDebit,
    decimal Debit,
    decimal? FunctionalCredit,
    decimal Credit);
