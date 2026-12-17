// <copyright file="ProductionOperationConfirmation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>A confirmation of an operation of a production order.</summary>
public sealed class ProductionOperationConfirmation : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the confirmation number.</summary>
    public string ConfirmationNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the order.</summary>
    public Guid ProductionOrderId { get; set; }

    /// <summary>Gets or sets the order operation.</summary>
    public Guid ProductionOrderOperationId { get; set; }

    /// <summary>Gets or sets the client key that makes a retry post once.</summary>
    public Guid? PostingUuid { get; set; }

    /// <summary>Gets or sets the setup minutes.</summary>
    public decimal SetupMinutes { get; set; }

    /// <summary>Gets or sets the run minutes.</summary>
    public decimal RunMinutes { get; set; }

    /// <summary>Gets or sets the labour minutes.</summary>
    public decimal LaborMinutes { get; set; }

    /// <summary>Gets or sets the downtime minutes.</summary>
    public decimal DowntimeMinutes { get; set; }

    /// <summary>Gets or sets the good quantity.</summary>
    public decimal GoodQuantity { get; set; }

    /// <summary>Gets or sets the scrapped quantity.</summary>
    public decimal ScrapQuantity { get; set; }

    /// <summary>Gets or sets the scrap reason.</summary>
    public string? ScrapReason { get; set; }

    /// <summary>Gets or sets a value indicating whether it finishes the operation.</summary>
    public bool IsFinal { get; set; }

    /// <summary>Gets or sets the labour cost.</summary>
    public decimal LaborCost { get; set; }

    /// <summary>Gets or sets the overhead cost.</summary>
    public decimal OverheadCost { get; set; }

    /// <summary>Gets or sets the posting date.</summary>
    public DateOnly PostingDate { get; set; }

    /// <summary>Gets or sets the journal entry.</summary>
    public Guid? JournalEntryId { get; set; }

    /// <summary>Gets or sets who confirmed.</summary>
    public Guid? ConfirmedBy { get; set; }

    /// <summary>Gets or sets when it was confirmed.</summary>
    public DateTime ConfirmedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
