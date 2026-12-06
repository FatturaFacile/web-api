// <copyright file="PayablesAgingLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// One open item in the detail of the payables aging.
/// </summary>
/// <param name="OpenItemId">The open item.</param>
/// <param name="DocumentNumber">The number of the document.</param>
/// <param name="Kind">"invoice" or "credit_note".</param>
/// <param name="DocumentDate">The document date.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="DaysPastDue">The days past due (zero when not yet due).</param>
/// <param name="Bucket">The aging bucket.</param>
/// <param name="Amount">The open amount.</param>
/// <param name="Status">The status of the item.</param>
/// <param name="OnHold">Whether the item is in dispute or blocked.</param>
public sealed record PayablesAgingLine(
    Guid OpenItemId,
    string DocumentNumber,
    string Kind,
    DateOnly DocumentDate,
    DateOnly DueDate,
    int DaysPastDue,
    string Bucket,
    decimal Amount,
    string Status,
    bool OnHold);
