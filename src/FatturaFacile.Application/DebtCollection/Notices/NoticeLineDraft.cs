// <copyright file="NoticeLineDraft.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>The share of a notice to create that concerns one open item.</summary>
/// <param name="ReceivableItemId">The open item.</param>
/// <param name="DocumentNumber">The number of the document of the item.</param>
/// <param name="DueDate">The due date of the item.</param>
/// <param name="Principal">The overdue amount.</param>
/// <param name="Interest">The interest.</param>
/// <param name="InterestDays">The days of delay the interest covers.</param>
/// <param name="RatePercent">The annual rate in percent.</param>
public sealed record NoticeLineDraft(Guid ReceivableItemId, string? DocumentNumber, DateOnly DueDate, decimal Principal, decimal Interest, int InterestDays, decimal RatePercent);
