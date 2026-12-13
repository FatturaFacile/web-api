// <copyright file="Pain008Transaction.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>One debit of a pain.008 file.</summary>
/// <param name="EndToEndId">The end-to-end id.</param>
/// <param name="Amount">The amount.</param>
/// <param name="SequenceType">FRST, RCUR, FNAL or OOFF.</param>
/// <param name="MandateId">The mandate reference.</param>
/// <param name="SignatureDate">The signature day.</param>
/// <param name="DebtorName">The debtor.</param>
/// <param name="DebtorIban">The debtor IBAN.</param>
/// <param name="DebtorBic">The debtor BIC.</param>
/// <param name="RemittanceInfo">The remittance information.</param>
/// <param name="OriginalMandateId">The reference before the amendment.</param>
/// <param name="OriginalDebtorIban">The IBAN before the amendment.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The fields of a debit.")]
public sealed record Pain008Transaction(
    string EndToEndId,
    decimal Amount,
    string SequenceType,
    string MandateId,
    DateOnly SignatureDate,
    string DebtorName,
    string DebtorIban,
    string? DebtorBic,
    string? RemittanceInfo,
    string? OriginalMandateId,
    string? OriginalDebtorIban);
