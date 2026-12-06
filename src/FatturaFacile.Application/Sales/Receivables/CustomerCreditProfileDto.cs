// <copyright file="CustomerCreditProfileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// The credit profile of a customer (Laravel "CustomerCreditProfileResource"; the amounts are numbers).
/// </summary>
/// <param name="Id">The profile identifier.</param>
/// <param name="TenantId">The tenant.</param>
/// <param name="CustomerId">The customer.</param>
/// <param name="CreditLimit">The credit limit.</param>
/// <param name="UsedCredit">The open receivables.</param>
/// <param name="PendingOrdersAmount">The committed orders not yet invoiced.</param>
/// <param name="TotalExposure">The total exposure.</param>
/// <param name="OverdueAmount">The overdue amount.</param>
/// <param name="MaxOverdueDays">The days of the oldest overdue invoice.</param>
/// <param name="CreditStatus">The credit standing.</param>
/// <param name="RiskRating">The risk rating.</param>
/// <param name="IsCreditHold">Whether the customer is on credit hold.</param>
/// <param name="HoldReason">The reason of the hold.</param>
/// <param name="LastEvaluatedAt">When the profile was last evaluated.</param>
/// <param name="CreatedAt">When the profile was created.</param>
/// <param name="UpdatedAt">When the profile was last updated.</param>
public sealed record CustomerCreditProfileDto(
    Guid Id,
    Guid? TenantId,
    Guid CustomerId,
    decimal CreditLimit,
    decimal UsedCredit,
    decimal PendingOrdersAmount,
    decimal TotalExposure,
    decimal OverdueAmount,
    int MaxOverdueDays,
    string CreditStatus,
    string RiskRating,
    bool IsCreditHold,
    string? HoldReason,
    DateTime? LastEvaluatedAt,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
