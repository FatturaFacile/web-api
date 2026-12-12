// <copyright file="BankAccountDetails.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Banking;

/// <summary>
/// The descriptive and limit fields of a bank account that a user may change after the account is opened.
/// </summary>
/// <param name="BranchName">The branch, or <see langword="null"/>.</param>
/// <param name="BicSwift">The BIC, or <see langword="null"/>.</param>
/// <param name="QrIban">The QR-IBAN, or <see langword="null"/>.</param>
/// <param name="QrIid">The institution identifier of the QR-IBAN, or <see langword="null"/>.</param>
/// <param name="BesrId">The BESR participant number, or <see langword="null"/>.</param>
/// <param name="PreferredPainVersion">The preferred pain.001 version ("03" or "09"), or <see langword="null"/>.</param>
/// <param name="ReconciliationTolerance">The amount difference the automatic matching accepts, or <see langword="null"/>.</param>
/// <param name="ReconciliationMaxFee">The largest bank fee the reconciliation deducts, or <see langword="null"/>.</param>
/// <param name="AccountNumber">The local account number, or <see langword="null"/>.</param>
/// <param name="AccountType">The type, see <see cref="BankAccountTypes"/>.</param>
/// <param name="OverdraftLimit">The overdraft limit.</param>
/// <param name="CreditLineLimit">The credit line limit.</param>
public sealed record BankAccountDetails(
    string? BranchName,
    string? BicSwift,
    string? QrIban,
    string? QrIid,
    string? BesrId,
    string? PreferredPainVersion,
    decimal? ReconciliationTolerance,
    decimal? ReconciliationMaxFee,
    string? AccountNumber,
    string AccountType,
    decimal OverdraftLimit,
    decimal CreditLineLimit);
