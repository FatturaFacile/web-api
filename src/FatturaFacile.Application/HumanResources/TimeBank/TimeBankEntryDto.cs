// <copyright file="TimeBankEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeBank;

/// <summary>A line of the time bank ledger.</summary>
public sealed record TimeBankEntryDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the employee (the user of the working time records).</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the kind of line.</summary>
    public string EntryType { get; init; } = string.Empty;

    /// <summary>Gets the signed minutes.</summary>
    public int Minutes { get; init; }

    /// <summary>Gets the signed hours, with two decimals.</summary>
    public decimal Hours { get; init; }

    /// <summary>Gets the day the line counts from.</summary>
    public DateOnly EffectiveDate { get; init; }

    /// <summary>Gets the last day the credit can be used.</summary>
    public DateOnly? ExpiresOn { get; init; }

    /// <summary>Gets the key that makes a conversion idempotent.</summary>
    public string? SourceKey { get; init; }

    /// <summary>Gets the minutes the cap kept out of the credit.</summary>
    public int CappedMinutes { get; init; }

    /// <summary>Gets the reason.</summary>
    public string? Reason { get; init; }

    /// <summary>Gets who wrote the line.</summary>
    public Guid? ActorId { get; init; }

    /// <summary>Gets the name of who wrote the line.</summary>
    public string? ActorName { get; init; }

    /// <summary>Gets the instant the line was written.</summary>
    public DateTime? CreatedAt { get; init; }
}
