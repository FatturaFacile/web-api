// <copyright file="F24DelegationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>A delegation; the lines are left out of the list.</summary>
/// <param name="Id">The delegation.</param>
/// <param name="BankAccountId">The account debited.</param>
/// <param name="TaxpayerFiscalCode">The fiscal code.</param>
/// <param name="TaxpayerName">The name.</param>
/// <param name="TaxpayerFirstName">The first name.</param>
/// <param name="TaxpayerBirthDate">The birth date.</param>
/// <param name="TaxpayerBirthPlace">The birth place.</param>
/// <param name="TaxpayerBirthProvince">The birth province.</param>
/// <param name="TaxpayerGender">The gender.</param>
/// <param name="PaymentDate">The payment date.</param>
/// <param name="Status">The status.</param>
/// <param name="TotalDebit">The debits.</param>
/// <param name="TotalCredit">The credits.</param>
/// <param name="TotalPayable">The balance.</param>
/// <param name="FileName">The file name.</param>
/// <param name="FileHash">The file hash.</param>
/// <param name="ValidatedAt">Validated.</param>
/// <param name="GeneratedAt">Generated.</param>
/// <param name="HasComplianceVisto">The compliance visto.</param>
/// <param name="ExportFormat">The export format.</param>
/// <param name="EntratelFileName">The Entratel file name.</param>
/// <param name="EntratelHash">The Entratel hash.</param>
/// <param name="ExportedAt">Exported.</param>
/// <param name="SubmittedAt">Submitted.</param>
/// <param name="SubmissionReference">The submission reference.</param>
/// <param name="SettledAt">Settled.</param>
/// <param name="RejectedAt">Rejected.</param>
/// <param name="RejectionReason">The rejection reason.</param>
/// <param name="QuietanzaDate">The quietanza date.</param>
/// <param name="QuietanzaProtocol">The quietanza protocol.</param>
/// <param name="QuietanzaBankReference">The quietanza bank reference.</param>
/// <param name="QuietanzaFileName">The receipt name.</param>
/// <param name="SettlementJournalId">The settlement journal.</param>
/// <param name="CompensationJournalId">The compensation journal.</param>
/// <param name="CreatedAt">Created.</param>
/// <param name="Lines">The lines.</param>
public sealed record F24DelegationDto(
    Guid Id,
    Guid? BankAccountId,
    string TaxpayerFiscalCode,
    string TaxpayerName,
    string? TaxpayerFirstName,
    DateOnly? TaxpayerBirthDate,
    string? TaxpayerBirthPlace,
    string? TaxpayerBirthProvince,
    string? TaxpayerGender,
    DateOnly PaymentDate,
    string Status,
    decimal TotalDebit,
    decimal TotalCredit,
    decimal TotalPayable,
    string? FileName,
    string? FileHash,
    DateTime? ValidatedAt,
    DateTime? GeneratedAt,
    bool HasComplianceVisto,
    string? ExportFormat,
    string? EntratelFileName,
    string? EntratelHash,
    DateTime? ExportedAt,
    DateTime? SubmittedAt,
    string? SubmissionReference,
    DateTime? SettledAt,
    DateTime? RejectedAt,
    string? RejectionReason,
    DateOnly? QuietanzaDate,
    string? QuietanzaProtocol,
    string? QuietanzaBankReference,
    string? QuietanzaFileName,
    Guid? SettlementJournalId,
    Guid? CompensationJournalId,
    DateTime? CreatedAt,
    IReadOnlyList<F24DelegationLineDto>? Lines);
