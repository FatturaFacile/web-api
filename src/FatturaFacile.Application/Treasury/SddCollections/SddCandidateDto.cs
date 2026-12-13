// <copyright file="SddCandidateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>A receivable to collect by direct debit.</summary>
/// <param name="ReceivableItemId">The receivable.</param>
/// <param name="CustomerId">The customer.</param>
/// <param name="DocumentNumber">The document.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="Amount">The open amount.</param>
/// <param name="Currency">The currency.</param>
/// <param name="MandateId">The mandate.</param>
/// <param name="MandateReference">The mandate reference.</param>
/// <param name="DebtorName">The debtor.</param>
/// <param name="NoticeDays">The notice period.</param>
/// <param name="NoticeValid">Whether a valid notice covers the debit.</param>
/// <param name="NotifiedAt">When the notice was given.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The fields of the resource.")]
public sealed record SddCandidateDto(
    Guid ReceivableItemId,
    Guid CustomerId,
    string? DocumentNumber,
    DateOnly DueDate,
    decimal Amount,
    string Currency,
    Guid MandateId,
    string MandateReference,
    string DebtorName,
    int NoticeDays,
    bool NoticeValid,
    DateTime? NotifiedAt);
