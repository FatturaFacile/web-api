// <copyright file="DueCalendarEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics;

/// <summary>A document falling due.</summary>
/// <param name="Direction">"in" or "out".</param>
/// <param name="DocumentId">The document.</param>
/// <param name="DocumentNumber">The number.</param>
/// <param name="ContactId">The counterparty.</param>
/// <param name="ContactName">The counterparty name.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="Outstanding">The amount left.</param>
/// <param name="Currency">The currency.</param>
/// <param name="PaymentStatus">The payment status.</param>
/// <param name="IsOverdue">Whether the due date has passed.</param>
public sealed record DueCalendarEntryDto(
    string Direction,
    Guid DocumentId,
    string DocumentNumber,
    Guid ContactId,
    string? ContactName,
    DateOnly DueDate,
    string Outstanding,
    string Currency,
    string PaymentStatus,
    bool IsOverdue);
