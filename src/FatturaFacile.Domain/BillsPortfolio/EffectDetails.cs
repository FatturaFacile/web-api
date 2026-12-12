// <copyright file="EffectDetails.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.BillsPortfolio;

/// <summary>
/// The details of an effect that do not change its accounting: domiciliation, parties as written on the instrument and notes.
/// </summary>
/// <param name="PaymentPlace">The place of payment.</param>
/// <param name="DomicileBankName">The bank the effect is domiciled at.</param>
/// <param name="Abi">The Italian bank code.</param>
/// <param name="Cab">The Italian branch code.</param>
/// <param name="Iban">The IBAN.</param>
/// <param name="SwissIid">The Swiss bank clearing number.</param>
/// <param name="Bic">The BIC.</param>
/// <param name="DrawerName">The drawer.</param>
/// <param name="DraweeName">The drawee.</param>
/// <param name="PayeeName">The payee.</param>
/// <param name="ValueDays">The value days.</param>
/// <param name="BankAccountId">The bank account of the company.</param>
/// <param name="Notes">The notes.</param>
public sealed record EffectDetails(
    string? PaymentPlace,
    string? DomicileBankName,
    string? Abi,
    string? Cab,
    string? Iban,
    string? SwissIid,
    string? Bic,
    string? DrawerName,
    string? DraweeName,
    string? PayeeName,
    int ValueDays,
    Guid? BankAccountId,
    string? Notes);
