// <copyright file="ProductionWipTransaction.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>One movement of the work in progress account of a production order (debit positive).</summary>
public sealed class ProductionWipTransaction : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the order.</summary>
    public Guid ProductionOrderId { get; set; }

    /// <summary>Gets or sets the type (material, conversion, output, variance).</summary>
    public string TransactionType { get; set; } = string.Empty;

    /// <summary>Gets or sets the signed amount.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the source type.</summary>
    public string SourceType { get; set; } = string.Empty;

    /// <summary>Gets or sets the source record.</summary>
    public Guid SourceId { get; set; }

    /// <summary>Gets or sets the journal entry.</summary>
    public Guid JournalEntryId { get; set; }

    /// <summary>Gets or sets the posting date.</summary>
    public DateOnly PostingDate { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
