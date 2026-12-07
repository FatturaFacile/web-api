// <copyright file="Pain002ReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Banking.Iso20022;

/// <summary>
/// The summary of a pain.002 payment status report.
/// </summary>
/// <param name="MessageId">The message identification of the report.</param>
/// <param name="OriginalMessageId">The message identification of the pain.001 file the report answers.</param>
/// <param name="GroupStatus">The status of the whole file, or <see langword="null"/> when the report gives none.</param>
/// <param name="Accepted">The number of accepted transfers.</param>
/// <param name="Rejected">The number of rejected transfers.</param>
/// <param name="Pending">The number of transfers that are still pending.</param>
/// <param name="Transactions">The transfers of the report.</param>
public sealed record Pain002ReportDto(
    string? MessageId,
    string? OriginalMessageId,
    string? GroupStatus,
    int Accepted,
    int Rejected,
    int Pending,
    IReadOnlyList<Pain002TransactionDto> Transactions);
