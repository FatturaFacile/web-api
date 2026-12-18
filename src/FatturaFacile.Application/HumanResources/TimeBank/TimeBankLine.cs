// <copyright file="TimeBankLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeBank;

/// <summary>A line to write to the time bank ledger.</summary>
/// <param name="UserId">The employee (the user of the working time records).</param>
/// <param name="EntryType">The kind of line.</param>
/// <param name="Minutes">The signed minutes.</param>
/// <param name="Date">The day the line counts from.</param>
/// <param name="ExpiresOn">The last day a credit can be used.</param>
/// <param name="SourceKey">The key that makes a conversion idempotent.</param>
/// <param name="CappedMinutes">The minutes the cap kept out of the credit.</param>
/// <param name="Reason">The reason.</param>
/// <param name="BySystem">Whether the system wrote the line, not the current user.</param>
public sealed record TimeBankLine(
    Guid UserId,
    string EntryType,
    int Minutes,
    DateOnly Date,
    DateOnly? ExpiresOn = null,
    string? SourceKey = null,
    int CappedMinutes = 0,
    string? Reason = null,
    bool BySystem = false);
