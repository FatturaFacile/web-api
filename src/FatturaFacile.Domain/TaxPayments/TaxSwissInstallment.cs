// <copyright file="TaxSwissInstallment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.TaxPayments;

/// <summary>An installment of a Swiss schedule ("tpc_swiss_installments").</summary>
public sealed class TaxSwissInstallment : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the schedule.</summary>
    public Guid ScheduleId { get; set; }

    /// <summary>Gets or sets the progressive number.</summary>
    public int InstallmentNumber { get; set; }

    /// <summary>Gets or sets the due date.</summary>
    public DateOnly DueDate { get; set; }

    /// <summary>Gets or sets the billed amount.</summary>
    public decimal BilledAmount { get; set; }

    /// <summary>Gets or sets the paid amount.</summary>
    public decimal PaidAmount { get; set; }

    /// <summary>Gets or sets the last payment date.</summary>
    public DateOnly? PaymentDate { get; set; }

    /// <summary>Gets or sets the status, see <see cref="TaxInstallmentStatuses"/>.</summary>
    public string Status { get; set; } = TaxInstallmentStatuses.Planned;

    /// <summary>Gets or sets the text of the QR-bill.</summary>
    public string? QrBillPayload { get; set; }

    /// <summary>Gets or sets the payment reference of the QR-bill.</summary>
    public string? QrBillReference { get; set; }

    /// <summary>Gets or sets the reference type, QRR, SCOR or NON.</summary>
    public string? QrBillReferenceType { get; set; }

    /// <summary>Gets or sets the creditor of the QR-bill.</summary>
    public string? QrBillCreditorName { get; set; }

    /// <summary>Gets or sets the creditor IBAN.</summary>
    public string? QrBillIban { get; set; }

    /// <summary>Gets or sets the currency of the QR-bill.</summary>
    public string? QrBillCurrency { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
