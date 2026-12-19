// <copyright file="ExpensePolicyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>An expense policy as returned to clients.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Jurisdiction">The jurisdiction.</param>
/// <param name="IsActive">True when the policy applies.</param>
/// <param name="DuplicateDetection">True when duplicates are reported.</param>
/// <param name="BlockNonTraceable">True when a payment that cannot be traced blocks the submission.</param>
/// <param name="ReceiptThreshold">The amount up to which no receipt is needed.</param>
/// <param name="MileageRatePerKm">The reimbursement per kilometre.</param>
/// <param name="PerDiemDailyLimit">The daily limit of the allowance.</param>
/// <param name="Rules">The rules.</param>
public sealed record ExpensePolicyDto(
    Guid Id,
    string Code,
    string Name,
    string Jurisdiction,
    bool IsActive,
    bool DuplicateDetection,
    bool BlockNonTraceable,
    decimal ReceiptThreshold,
    decimal? MileageRatePerKm,
    decimal? PerDiemDailyLimit,
    IReadOnlyList<ExpensePolicyRuleDto> Rules);
