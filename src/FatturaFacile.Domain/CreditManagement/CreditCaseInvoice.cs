// <copyright file="CreditCaseInvoice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CreditManagement;

/// <summary>
/// An invoice under collection in a case, with the amount that was outstanding when last refreshed; the Laravel table
/// "credit_case_invoices".
/// </summary>
public sealed class CreditCaseInvoice : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the case.</summary>
    public Guid CaseId { get; set; }

    /// <summary>Gets or sets the invoice.</summary>
    public Guid InvoiceId { get; set; }

    /// <summary>Gets or sets the number of the invoice.</summary>
    public string InvoiceNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the due date.</summary>
    public DateOnly? DueOn { get; set; }

    /// <summary>Gets or sets the amount outstanding when last refreshed.</summary>
    public decimal OutstandingAmount { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
