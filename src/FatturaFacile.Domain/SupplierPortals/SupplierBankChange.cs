// <copyright file="SupplierBankChange.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierPortals;

/// <summary>A request to change the bank account of a supplier, applied only after a callback and two approvals.</summary>
public sealed class SupplierBankChange : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the supplier.</summary>
    public Guid SupplierId { get; set; }

    /// <summary>Gets or sets where it came from: internal or portal.</summary>
    public string Source { get; set; } = string.Empty;

    /// <summary>Gets or sets the user who entered it; none when the supplier did.</summary>
    public Guid? RequestedBy { get; set; }

    /// <summary>Gets or sets the account holder.</summary>
    public string AccountHolder { get; set; } = string.Empty;

    /// <summary>Gets or sets the new IBAN.</summary>
    public string Iban { get; set; } = string.Empty;

    /// <summary>Gets or sets the BIC.</summary>
    public string? Bic { get; set; }

    /// <summary>Gets or sets the bank.</summary>
    public string? BankName { get; set; }

    /// <summary>Gets or sets the IBAN on file when it was asked.</summary>
    public string? PreviousIban { get; set; }

    /// <summary>Gets or sets the reason.</summary>
    public string? Reason { get; set; }

    /// <summary>Gets or sets the status: pending, applied, rejected or cancelled.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Gets or sets when it was confirmed by phone.</summary>
    public DateTime? CallbackVerifiedAt { get; set; }

    /// <summary>Gets or sets who confirmed it.</summary>
    public Guid? CallbackVerifiedBy { get; set; }

    /// <summary>Gets or sets the note of the call.</summary>
    public string? CallbackNote { get; set; }

    /// <summary>Gets or sets the decision time.</summary>
    public DateTime? DecidedAt { get; set; }

    /// <summary>Gets or sets when the IBAN was changed.</summary>
    public DateTime? AppliedAt { get; set; }

    /// <summary>Gets or sets why it was rejected.</summary>
    public string? RejectionReason { get; set; }

    /// <summary>Gets or sets the counter that refuses two decisions taken at once.</summary>
    public int Revision { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
