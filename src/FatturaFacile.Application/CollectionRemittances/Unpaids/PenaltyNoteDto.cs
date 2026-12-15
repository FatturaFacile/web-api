// <copyright file="PenaltyNoteDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollectionRemittances.Unpaids;

/// <summary>An expense recovery debit note.</summary>
public sealed class PenaltyNoteDto
{
    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the number.</summary>
    public string NoteNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the status: DRAFT, ISSUED or PAID.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Gets or sets the amount.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary>Gets or sets the issue day.</summary>
    public DateOnly IssueDate { get; set; }
}
