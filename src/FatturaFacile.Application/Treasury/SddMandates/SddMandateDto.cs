// <copyright file="SddMandateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Treasury.SddMandates;

/// <summary>A SEPA Direct Debit mandate.</summary>
/// <param name="Id">The mandate.</param>
/// <param name="CustomerId">The debtor customer.</param>
/// <param name="BankAccountId">The creditor account.</param>
/// <param name="MandateReference">The reference.</param>
/// <param name="Scheme">CORE or B2B.</param>
/// <param name="SequenceMode">RECURRENT or ONE_OFF.</param>
/// <param name="NextSequenceType">The sequence type of the next collection.</param>
/// <param name="Status">The status.</param>
/// <param name="SignatureDate">The signature day.</param>
/// <param name="ValidUntil">The last day of validity.</param>
/// <param name="DebtorName">The debtor name.</param>
/// <param name="DebtorIban">The debtor IBAN.</param>
/// <param name="DebtorBic">The debtor BIC.</param>
/// <param name="CreditorIdentifier">The creditor identifier.</param>
/// <param name="NoticeDays">The days of notice.</param>
/// <param name="CollectionsCount">The number of collections.</param>
/// <param name="FirstSubmittedAt">When the first collection was submitted.</param>
/// <param name="LastCollectionDate">The last collection day.</param>
/// <param name="PreviousMandateReference">The reference before the amendment.</param>
/// <param name="PreviousDebtorIban">The IBAN before the amendment.</param>
/// <param name="AmendmentCount">The number of amendments.</param>
/// <param name="SedaStatus">The alignment status.</param>
/// <param name="DocumentName">The signed document.</param>
/// <param name="HasDocument">Whether a signed document is attached.</param>
/// <param name="SuspendedAt">When it was suspended.</param>
/// <param name="RevokedAt">When it was revoked.</param>
/// <param name="RevocationReason">Why it was revoked.</param>
/// <param name="Events">The consent log, when asked.</param>
/// <param name="CreatedAt">When it was registered.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The fields of the resource.")]
public sealed record SddMandateDto(
    Guid Id,
    Guid CustomerId,
    Guid? BankAccountId,
    string MandateReference,
    string Scheme,
    string SequenceMode,
    string NextSequenceType,
    string Status,
    DateOnly SignatureDate,
    DateOnly? ValidUntil,
    string DebtorName,
    string DebtorIban,
    string? DebtorBic,
    string? CreditorIdentifier,
    int NoticeDays,
    int CollectionsCount,
    DateTime? FirstSubmittedAt,
    DateOnly? LastCollectionDate,
    string? PreviousMandateReference,
    string? PreviousDebtorIban,
    int AmendmentCount,
    string SedaStatus,
    string? DocumentName,
    bool HasDocument,
    DateTime? SuspendedAt,
    DateTime? RevokedAt,
    string? RevocationReason,
    IReadOnlyList<SddMandateEventDto>? Events,
    DateTime? CreatedAt);
