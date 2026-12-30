// <copyright file="ChildcareMonthlyBillDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>The bill of a child for a month.</summary>
/// <param name="Id">The bill.</param>
/// <param name="ChildId">The child.</param>
/// <param name="Period">The month.</param>
/// <param name="AttendedDays">Days present.</param>
/// <param name="Meals">Meals billed.</param>
/// <param name="GrossAmount">Fees before the subsidy.</param>
/// <param name="SubsidyAmount">Subsidy.</param>
/// <param name="NetAmount">Fees after the subsidy.</param>
/// <param name="SubsidyRuleId">The rule applied.</param>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="ChildName">The name of the child.</param>
/// <param name="ContactId">The billing contact.</param>
/// <param name="ContactName">The name of the billing contact.</param>
/// <param name="Status">draft (not invoiced), issued or paid.</param>
/// <param name="Currency">The currency of the invoice.</param>
/// <param name="CreatedAt">When it was computed.</param>
/// <param name="UpdatedAt">When it was changed.</param>
public sealed record ChildcareMonthlyBillDto(
    Guid Id,
    Guid ChildId,
    string Period,
    int AttendedDays,
    int Meals,
    decimal GrossAmount,
    decimal SubsidyAmount,
    decimal NetAmount,
    Guid? SubsidyRuleId,
    Guid? InvoiceId,
    string? ChildName,
    Guid? ContactId,
    string? ContactName,
    string Status,
    string Currency,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
