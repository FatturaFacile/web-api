// <copyright file="SalFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>The amounts of a SAL progress certificate.</summary>
/// <param name="CumulativeGrossEarnedValue">The contract value times the cumulative completion.</param>
/// <param name="CurrentPeriodGrossSal">The cumulative gross less the cumulative gross of the previous certificates.</param>
/// <param name="AdvanceDeductionAmount">The advance recouped by the certificate.</param>
/// <param name="GuaranteeRetentionWithheld">The retention withheld on payment.</param>
/// <param name="InvoiceAmount">The gross of the period less the advance deduction (the VAT base).</param>
/// <param name="NetBillableAmount">The invoice amount less the retention (what the customer pays now, VAT excluded).</param>
/// <param name="IsFinal">Whether the certificate completes the contract.</param>
public sealed record SalFigures(
    decimal CumulativeGrossEarnedValue,
    decimal CurrentPeriodGrossSal,
    decimal AdvanceDeductionAmount,
    decimal GuaranteeRetentionWithheld,
    decimal InvoiceAmount,
    decimal NetBillableAmount,
    bool IsFinal);
