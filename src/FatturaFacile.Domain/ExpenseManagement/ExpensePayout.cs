// <copyright file="ExpensePayout.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ExpenseManagement;

/// <summary>The payment of an approved expense report handed over to the bank or to the payroll.</summary>
public sealed class ExpensePayout : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the report.</summary>
    public Guid ExpenseReportId { get; set; }

    /// <summary>Gets or sets the channel, see <see cref="ExpensePayoutChannels"/>.</summary>
    public string Channel { get; set; } = ExpensePayoutChannels.Pain001;

    /// <summary>Gets or sets the status, see <see cref="ExpensePayoutStatuses"/>.</summary>
    public string Status { get; set; } = ExpensePayoutStatuses.Exported;

    /// <summary>Gets or sets the identifier of the message sent to the bank.</summary>
    public string? MessageId { get; set; }

    /// <summary>Gets or sets the amount paid.</summary>
    public decimal TotalAmount { get; set; }

    /// <summary>Gets or sets the part of the amount that is taxable income of the employee.</summary>
    public decimal TaxableAmount { get; set; }

    /// <summary>Gets or sets the part of the amount that is exempt.</summary>
    public decimal ExemptAmount { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the day the payment is executed.</summary>
    public DateOnly? ExecutionDate { get; set; }

    /// <summary>Gets or sets the name of the exported file.</summary>
    public string? FileName { get; set; }

    /// <summary>Gets or sets the disk of the exported file.</summary>
    public string? Disk { get; set; }

    /// <summary>Gets or sets the path of the exported file.</summary>
    public string? Path { get; set; }

    /// <summary>Gets or sets the JSON payload handed over.</summary>
    public string? PayloadJson { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
