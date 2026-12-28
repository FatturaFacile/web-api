// <copyright file="HealthExpense.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HealthExpenses;

/// <summary>
/// An invoice or commercial document flagged as a health expense for the Sistema Tessera Sanitaria. Health data: keep it out of
/// logs; the fiscal code of the patient is stored protected and is only read back by the yearly data export.
/// </summary>
public sealed class HealthExpense : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the kind of the flagged document, one of <see cref="HealthExpenseDocumentTypes"/>.</summary>
    public string DocumentType { get; set; } = HealthExpenseDocumentTypes.Invoice;

    /// <summary>Gets or sets the flagged document.</summary>
    public Guid DocumentId { get; set; }

    /// <summary>Gets or sets the Sistema TS document kind: "F" invoice, "D" commercial document.</summary>
    public string DocumentKind { get; set; } = "F";

    /// <summary>Gets or sets the number of the document.</summary>
    public string DocumentNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the issue date of the document.</summary>
    public DateOnly IssueDate { get; set; }

    /// <summary>Gets or sets the payment date.</summary>
    public DateOnly PaymentDate { get; set; }

    /// <summary>Gets or sets a value indicating whether the document was paid in advance of its issue.</summary>
    public bool IsAdvancePayment { get; set; }

    /// <summary>Gets or sets the expense type, one of <see cref="HealthExpenseTypes"/>.</summary>
    public string ExpenseType { get; set; } = string.Empty;

    /// <summary>Gets or sets the flag of the expense type ("1" or "2").</summary>
    public string? ExpenseFlag { get; set; }

    /// <summary>Gets or sets the amount.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the VAT rate; exclusive with <see cref="VatNature"/>.</summary>
    public decimal? TaxRate { get; set; }

    /// <summary>Gets or sets the VAT nature code.</summary>
    public string? VatNature { get; set; }

    /// <summary>Gets or sets the number of the issuing device.</summary>
    public string DeviceNumber { get; set; } = "1";

    /// <summary>Gets or sets the protected fiscal code of the patient; null when the patient opposes the transmission.</summary>
    public string? PatientFiscalCodeProtected { get; set; }

    /// <summary>Gets or sets a value indicating whether the patient opposes the transmission.</summary>
    public bool PatientOpposition { get; set; }

    /// <summary>Gets or sets a value indicating whether the payment is traceable.</summary>
    public bool PaymentTraceable { get; set; }

    /// <summary>Gets or sets the Sistema TS operation; "I" is an insert.</summary>
    public string Operation { get; set; } = "I";

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
