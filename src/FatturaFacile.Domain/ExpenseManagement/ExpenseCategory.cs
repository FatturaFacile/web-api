// <copyright file="ExpenseCategory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ExpenseManagement;

/// <summary>A category of expense; a row without tenant is shared and a row of the company with the same code overrides it.</summary>
public sealed class ExpenseCategory : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name, when the company names it.</summary>
    public string? Name { get; set; }

    /// <summary>Gets or sets a value indicating whether it is a meal.</summary>
    public bool IsMeal { get; set; }

    /// <summary>Gets or sets a value indicating whether it is lodging.</summary>
    public bool IsLodging { get; set; }

    /// <summary>Gets or sets a value indicating whether it is a transport.</summary>
    public bool IsTransport { get; set; }

    /// <summary>Gets or sets a value indicating whether it is a mileage claim.</summary>
    public bool IsMileage { get; set; }

    /// <summary>Gets or sets a value indicating whether the VAT can be recovered.</summary>
    public bool VatRecoverable { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether a receipt is needed.</summary>
    public bool RequiresReceipt { get; set; } = true;

    /// <summary>Gets or sets the default ledger account.</summary>
    public string? DefaultGlAccountCode { get; set; }

    /// <summary>Gets or sets the default VAT code.</summary>
    public string? DefaultVatCode { get; set; }

    /// <summary>Gets or sets the default VAT rate.</summary>
    public decimal DefaultVatRate { get; set; }

    /// <summary>Gets or sets the sort order.</summary>
    public int SortOrder { get; set; }

    /// <summary>Gets or sets a value indicating whether the category is offered.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
