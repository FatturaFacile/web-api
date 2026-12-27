// <copyright file="OaiReceipt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.OpenApiInvoice;

/// <summary>An Italian receipt or e-receipt: a sale, a return or a void ("oai_receipts").</summary>
public sealed class OaiReceipt : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the kind, one of <see cref="OaiReceiptKinds"/>.</summary>
    public string Kind { get; set; } = OaiReceiptKinds.Receipt;

    /// <summary>Gets or sets the identifier at OpenAPI.com.</summary>
    public string? RemoteId { get; set; }

    /// <summary>Gets or sets the fiscal identifier.</summary>
    public string? FiscalId { get; set; }

    /// <summary>Gets or sets the type: sale, return or void.</summary>
    public string Type { get; set; } = "sale";

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = "new";

    /// <summary>Gets or sets the document number.</summary>
    public string? DocumentNumber { get; set; }

    /// <summary>Gets or sets the date of the document.</summary>
    public DateTime? DocumentDate { get; set; }

    /// <summary>Gets or sets the total.</summary>
    public decimal? TotalAmount { get; set; }

    /// <summary>Gets or sets the identifier of the sale a return or void refers to.</summary>
    public string? ParentReceiptId { get; set; }

    /// <summary>Gets or sets the store.</summary>
    public string? StoreId { get; set; }

    /// <summary>Gets or sets the cash register.</summary>
    public string? CrId { get; set; }

    /// <summary>Gets or sets the cashier.</summary>
    public string? CashierId { get; set; }

    /// <summary>Gets or sets a value indicating whether it can be voided.</summary>
    public bool IsVoidable { get; set; }

    /// <summary>Gets or sets a value indicating whether products can be returned.</summary>
    public bool IsReturnable { get; set; }

    /// <summary>Gets or sets the JSON of the products.</summary>
    public string? ItemsJson { get; set; }

    /// <summary>Gets or sets the JSON that was submitted, without credentials and personal data.</summary>
    public string? RequestPayloadJson { get; set; }

    /// <summary>Gets or sets the JSON of the document as the service describes it.</summary>
    public string? PayloadJson { get; set; }

    /// <summary>Gets or sets the error code of the service.</summary>
    public string? ErrorCode { get; set; }

    /// <summary>Gets or sets the error message of the service.</summary>
    public string? ErrorMessage { get; set; }

    /// <summary>Gets or sets when the receipt was flagged for the night queue of the tax agency.</summary>
    public DateTime? QueuedWindowNoticeAt { get; set; }

    /// <summary>Gets or sets when the row was last answered by the service.</summary>
    public DateTime? LastSyncedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
