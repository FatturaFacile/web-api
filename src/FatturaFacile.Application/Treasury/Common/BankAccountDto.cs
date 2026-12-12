// <copyright file="BankAccountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Common;

/// <summary>
/// A bank account of the company (Laravel "BankAccountResource").
/// </summary>
/// <param name="Id">The bank account.</param>
/// <param name="TenantId">The tenant.</param>
/// <param name="BankName">The name of the bank.</param>
/// <param name="BranchName">The branch.</param>
/// <param name="Iban">The IBAN.</param>
/// <param name="BicSwift">The BIC.</param>
/// <param name="QrIban">The QR-IBAN.</param>
/// <param name="QrIid">The institution identifier of the QR-IBAN.</param>
/// <param name="BesrId">The BESR participant number.</param>
/// <param name="PreferredPainVersion">The preferred pain.001 version.</param>
/// <param name="ReconciliationTolerance">The amount difference the automatic reconciliation accepts.</param>
/// <param name="ReconciliationMaxFee">The largest bank fee the reconciliation deducts.</param>
/// <param name="AccountNumber">The local account number.</param>
/// <param name="Currency">The currency.</param>
/// <param name="AccountType">The type of the account.</param>
/// <param name="GlAccountId">The ledger account of the bank.</param>
/// <param name="CurrentBalance">The running balance.</param>
/// <param name="AvailableBalance">The available balance.</param>
/// <param name="OverdraftLimit">The overdraft limit.</param>
/// <param name="CreditLineLimit">The credit line limit.</param>
/// <param name="IsDefault">Whether the account is the default one.</param>
/// <param name="IsActive">Whether the account is in use.</param>
/// <param name="IsPoolHeader">Whether the account heads a cash pool.</param>
/// <param name="CreatedAt">When the account was created.</param>
/// <param name="UpdatedAt">When the account was last changed.</param>
public sealed record BankAccountDto(
    Guid Id,
    Guid? TenantId,
    string BankName,
    string? BranchName,
    string Iban,
    string? BicSwift,
    string? QrIban,
    string? QrIid,
    string? BesrId,
    string? PreferredPainVersion,
    decimal? ReconciliationTolerance,
    decimal? ReconciliationMaxFee,
    string? AccountNumber,
    string Currency,
    string AccountType,
    Guid? GlAccountId,
    decimal CurrentBalance,
    decimal AvailableBalance,
    decimal OverdraftLimit,
    decimal CreditLineLimit,
    bool IsDefault,
    bool IsActive,
    bool IsPoolHeader,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
