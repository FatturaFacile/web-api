// <copyright file="SalCertificateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>A SAL progress certificate.</summary>
public sealed record SalCertificateDto
{
    /// <summary>Gets the certificate.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the billing contract.</summary>
    public Guid BillingContractId { get; init; }

    /// <summary>Gets the number within the contract.</summary>
    public int SalNumber { get; init; }

    /// <summary>Gets the start of the period.</summary>
    public DateOnly PeriodStartDate { get; init; }

    /// <summary>Gets the end of the period.</summary>
    public DateOnly PeriodEndDate { get; init; }

    /// <summary>Gets the previous cumulative completion.</summary>
    public decimal PreviousCompletionPercent { get; init; }

    /// <summary>Gets the cumulative completion.</summary>
    public decimal CumulativeCompletionPercent { get; init; }

    /// <summary>Gets the cumulative gross earned value.</summary>
    public decimal CumulativeGrossEarnedValue { get; init; }

    /// <summary>Gets the cumulative gross of the previous certificates.</summary>
    public decimal PreviousSalCumulativeBilled { get; init; }

    /// <summary>Gets the gross of the period.</summary>
    public decimal CurrentPeriodGrossSal { get; init; }

    /// <summary>Gets the advance deducted.</summary>
    public decimal AdvanceDeductionAmount { get; init; }

    /// <summary>Gets the retention withheld.</summary>
    public decimal GuaranteeRetentionWithheld { get; init; }

    /// <summary>Gets the amount invoiced.</summary>
    public decimal InvoiceAmount { get; init; }

    /// <summary>Gets the amount the customer pays now.</summary>
    public decimal NetBillableAmount { get; init; }

    /// <summary>Gets a value indicating whether the certificate is the final one.</summary>
    public bool IsFinal { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets when the customer approved.</summary>
    public DateTime? CustomerApprovedAt { get; init; }

    /// <summary>Gets who approved on the customer side.</summary>
    public string? CustomerApprovedBy { get; init; }

    /// <summary>Gets the sales invoice.</summary>
    public Guid? SalesInvoiceId { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Describes a certificate.</summary>
    /// <param name="sal">The certificate.</param>
    /// <returns>The description.</returns>
    public static SalCertificateDto From(PrjSalCertificate sal)
    {
        ArgumentNullException.ThrowIfNull(sal);
        return new SalCertificateDto
        {
            Id = sal.Id,
            ProjectId = sal.ProjectId,
            BillingContractId = sal.BillingContractId,
            SalNumber = sal.SalNumber,
            PeriodStartDate = sal.PeriodStartDate,
            PeriodEndDate = sal.PeriodEndDate,
            PreviousCompletionPercent = sal.PreviousCompletionPercent,
            CumulativeCompletionPercent = sal.CumulativeCompletionPercent,
            CumulativeGrossEarnedValue = sal.CumulativeGrossEarnedValue,
            PreviousSalCumulativeBilled = sal.PreviousSalCumulativeBilled,
            CurrentPeriodGrossSal = sal.CurrentPeriodGrossSal,
            AdvanceDeductionAmount = sal.AdvanceDeductionAmount,
            GuaranteeRetentionWithheld = sal.GuaranteeRetentionWithheld,
            InvoiceAmount = sal.InvoiceAmount,
            NetBillableAmount = sal.NetBillableAmount,
            IsFinal = sal.IsFinal,
            Status = sal.Status,
            CustomerApprovedAt = sal.CustomerApprovedAt,
            CustomerApprovedBy = sal.CustomerApprovedBy,
            SalesInvoiceId = sal.SalesInvoiceId,
            Notes = sal.Notes,
        };
    }
}
