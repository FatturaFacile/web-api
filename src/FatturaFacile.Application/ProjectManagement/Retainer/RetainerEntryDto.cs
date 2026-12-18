// <copyright file="RetainerEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Retainer;

/// <summary>A movement of the prepaid retainer.</summary>
public sealed record RetainerEntryDto
{
    /// <summary>Gets the movement.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the type: top_up or consumption.</summary>
    public string EntryType { get; init; } = string.Empty;

    /// <summary>Gets the kind of document burned.</summary>
    public string? SourceType { get; init; }

    /// <summary>Gets the document burned.</summary>
    public Guid? SourceId { get; init; }

    /// <summary>Gets the date.</summary>
    public DateOnly EntryDate { get; init; }

    /// <summary>Gets the hours.</summary>
    public decimal Hours { get; init; }

    /// <summary>Gets the amount.</summary>
    public decimal Amount { get; init; }

    /// <summary>Gets the hours left after the movement.</summary>
    public decimal BalanceHoursAfter { get; init; }

    /// <summary>Gets the amount left after the movement.</summary>
    public decimal BalanceAmountAfter { get; init; }

    /// <summary>Gets the note.</summary>
    public string? Note { get; init; }
}
