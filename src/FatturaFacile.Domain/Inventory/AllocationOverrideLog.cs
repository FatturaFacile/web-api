// <copyright file="AllocationOverrideLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// The audit record of one manual override of the FEFO sequence or of the minimum residual shelf life a customer asked for (table
/// "allocation_override_logs"). Rows are only ever inserted: the record has no way to change after it is built.
/// </summary>
/// <param name="violationType">The kind of rule that was overridden ("shelf_life" or "fefo_sequence").</param>
/// <param name="enforcementMode">The enforcement mode of the rule that was overridden.</param>
/// <param name="overrideReasonCode">The reason code of the override.</param>
/// <param name="justificationNotes">The justification the manager gave.</param>
/// <param name="authorizedByUserId">The user that authorised the override.</param>
/// <param name="authorizedAt">When the override was authorised (UTC).</param>
public sealed class AllocationOverrideLog(string violationType, string enforcementMode, string overrideReasonCode, string justificationNotes, Guid authorizedByUserId, DateTime authorizedAt)
    : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The violation of the minimum residual shelf life of a customer.
    /// </summary>
    public const string ShelfLifeViolation = "shelf_life";

    /// <summary>
    /// The violation of the first-expired-first-out sequence.
    /// </summary>
    public const string FefoSequenceViolation = "fefo_sequence";

    /// <summary>
    /// The violation types.
    /// </summary>
    public static readonly IReadOnlyList<string> ViolationTypes = [ShelfLifeViolation, FefoSequenceViolation];

    /// <summary>
    /// The reason codes of an override.
    /// </summary>
    public static readonly IReadOnlyList<string> ReasonCodes = ["customer_agreement", "damaged_packaging", "accessibility", "sample_request", "manager_exception"];

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the sales order the override was for, if any.
    /// </summary>
    public Guid? SalesOrderId { get; private set; }

    /// <summary>
    /// Gets the sales order line the override was for, if any.
    /// </summary>
    public Guid? SalesOrderLineId { get; private set; }

    /// <summary>
    /// Gets the pick list the override was for, if any.
    /// </summary>
    public Guid? PickListId { get; private set; }

    /// <summary>
    /// Gets the pick line the override was for, if any.
    /// </summary>
    public Guid? PickLineId { get; private set; }

    /// <summary>
    /// Gets the stock item, if any.
    /// </summary>
    public Guid? StockItemId { get; private set; }

    /// <summary>
    /// Gets the catalogue product, if any.
    /// </summary>
    public Guid? ProductId { get; private set; }

    /// <summary>
    /// Gets the lot that was picked, if any.
    /// </summary>
    public Guid? SelectedLotId { get; private set; }

    /// <summary>
    /// Gets the lot the FEFO sequence recommended, if any.
    /// </summary>
    public Guid? RecommendedFefoLotId { get; private set; }

    /// <summary>
    /// Gets the violation type.
    /// </summary>
    public string ViolationType { get; } = violationType;

    /// <summary>
    /// Gets the enforcement mode.
    /// </summary>
    public string EnforcementMode { get; } = enforcementMode;

    /// <summary>
    /// Gets the reason code.
    /// </summary>
    public string OverrideReasonCode { get; } = overrideReasonCode;

    /// <summary>
    /// Gets the justification.
    /// </summary>
    public string JustificationNotes { get; } = justificationNotes;

    /// <summary>
    /// Gets the residual days the picked lot had.
    /// </summary>
    public int? CalculatedResidualDays { get; private set; }

    /// <summary>
    /// Gets the residual percent the picked lot had.
    /// </summary>
    public decimal? CalculatedResidualPercent { get; private set; }

    /// <summary>
    /// Gets the residual days that were required.
    /// </summary>
    public int? RequiredResidualDays { get; private set; }

    /// <summary>
    /// Gets the residual percent that was required.
    /// </summary>
    public decimal? RequiredResidualPercent { get; private set; }

    /// <summary>
    /// Gets the user that asked for the override, if any.
    /// </summary>
    public Guid? RequestedByUserId { get; private set; }

    /// <summary>
    /// Gets the user that authorised the override.
    /// </summary>
    public Guid AuthorizedByUserId { get; } = authorizedByUserId;

    /// <summary>
    /// Gets when the override was authorised (UTC).
    /// </summary>
    public DateTime AuthorizedAt { get; } = authorizedAt;

    /// <summary>
    /// Gets the address the authorisation came from, if known.
    /// </summary>
    public string? IpAddress { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the documents the override refers to.
    /// </summary>
    /// <param name="salesOrderId">The sales order.</param>
    /// <param name="salesOrderLineId">The sales order line.</param>
    /// <param name="pickListId">The pick list.</param>
    /// <param name="pickLineId">The pick line.</param>
    public void ReferToDocuments(Guid? salesOrderId, Guid? salesOrderLineId, Guid? pickListId, Guid? pickLineId)
    {
        SalesOrderId = salesOrderId;
        SalesOrderLineId = salesOrderLineId;
        PickListId = pickListId;
        PickLineId = pickLineId;
    }

    /// <summary>
    /// Sets the item and the lots the override refers to.
    /// </summary>
    /// <param name="stockItemId">The stock item.</param>
    /// <param name="productId">The product.</param>
    /// <param name="selectedLotId">The lot that was picked.</param>
    /// <param name="recommendedFefoLotId">The lot the FEFO sequence recommended.</param>
    public void ReferToStock(Guid? stockItemId, Guid? productId, Guid? selectedLotId, Guid? recommendedFefoLotId)
    {
        StockItemId = stockItemId;
        ProductId = productId;
        SelectedLotId = selectedLotId;
        RecommendedFefoLotId = recommendedFefoLotId;
    }

    /// <summary>
    /// Sets the residual shelf life of the lot and the one that was required.
    /// </summary>
    /// <param name="calculatedDays">The residual days of the lot.</param>
    /// <param name="calculatedPercent">The residual percent of the lot.</param>
    /// <param name="requiredDays">The residual days required.</param>
    /// <param name="requiredPercent">The residual percent required.</param>
    public void Measure(int? calculatedDays, decimal? calculatedPercent, int? requiredDays, decimal? requiredPercent)
    {
        CalculatedResidualDays = calculatedDays;
        CalculatedResidualPercent = calculatedPercent;
        RequiredResidualDays = requiredDays;
        RequiredResidualPercent = requiredPercent;
    }

    /// <summary>
    /// Sets who asked for the override and where the authorisation came from.
    /// </summary>
    /// <param name="requestedByUserId">The user that asked.</param>
    /// <param name="ipAddress">The address.</param>
    public void Request(Guid? requestedByUserId, string? ipAddress)
    {
        RequestedByUserId = requestedByUserId;
        IpAddress = ipAddress;
    }
}
