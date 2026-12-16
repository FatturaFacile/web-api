// <copyright file="NoticeLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>The share of a notice that concerns one open item.</summary>
public sealed record NoticeLineDto
{
    /// <summary>Gets the open item.</summary>
    public Guid ReceivableItemId { get; init; }

    /// <summary>Gets the number of the document of the item.</summary>
    public string? DocumentNumber { get; init; }

    /// <summary>Gets the due date.</summary>
    public DateOnly DueDate { get; init; }

    /// <summary>Gets the overdue amount.</summary>
    public decimal Principal { get; init; }

    /// <summary>Gets the interest.</summary>
    public decimal Interest { get; init; }

    /// <summary>Gets the days of delay the interest covers.</summary>
    public int InterestDays { get; init; }

    /// <summary>Gets the annual rate in percent.</summary>
    public decimal RatePercent { get; init; }
}
