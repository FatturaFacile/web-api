// <copyright file="StockPickList.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A pick list (table "stock_pick_lists"): the numbered, ordered walk through a warehouse that takes the stock of a request, with the
/// <see cref="StockPickLine"/> stops and the shortages the warehouse could not cover.
/// </summary>
/// <param name="warehouseId">The warehouse.</param>
/// <param name="pickListNumber">The number.</param>
public sealed class StockPickList(Guid warehouseId, string pickListNumber) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The status of a list nobody is assigned to.
    /// </summary>
    public const string Draft = "draft";

    /// <summary>
    /// The status of a list assigned to a picker.
    /// </summary>
    public const string Assigned = "assigned";

    /// <summary>
    /// The status of a list that is being picked.
    /// </summary>
    public const string Picking = "picking";

    /// <summary>
    /// The status of a list whose stops are all closed.
    /// </summary>
    public const string Completed = "completed";

    /// <summary>
    /// The status of a cancelled list.
    /// </summary>
    public const string Cancelled = "cancelled";

    /// <summary>
    /// The status of a shipped list.
    /// </summary>
    public const string Shipped = "shipped";

    /// <summary>
    /// The maximum length of the origin document type.
    /// </summary>
    public const int OriginTypeMaxLength = 255;

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the company of the list, if scoped.
    /// </summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the warehouse.
    /// </summary>
    public Guid WarehouseId { get; } = warehouseId;

    /// <summary>
    /// Gets the number.
    /// </summary>
    public string PickListNumber { get; } = pickListNumber;

    /// <summary>
    /// Gets the picker the list is assigned to.
    /// </summary>
    public Guid? AssignedPickerUserId { get; private set; }

    /// <summary>
    /// Gets the status.
    /// </summary>
    public string Status { get; private set; } = Draft;

    /// <summary>
    /// Gets the type of the document the list was generated for.
    /// </summary>
    public string? OriginDocumentType { get; private set; }

    /// <summary>
    /// Gets the document the list was generated for.
    /// </summary>
    public Guid? OriginDocumentId { get; private set; }

    /// <summary>
    /// Gets the JSON of the shortages (what the warehouse could not cover), if any.
    /// </summary>
    public string? Shortages { get; private set; }

    /// <summary>
    /// Gets when the list was completed.
    /// </summary>
    public DateTime? CompletedAt { get; private set; }

    /// <summary>
    /// Gets the pick wave of the list, if any.
    /// </summary>
    public Guid? PickWaveId { get; private set; }

    /// <summary>
    /// Gets the delivery note of the shipment, if any.
    /// </summary>
    public Guid? DeliveryNoteId { get; private set; }

    /// <summary>
    /// Gets when the list was shipped.
    /// </summary>
    public DateTime? ShippedAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Assigns the company.
    /// </summary>
    /// <param name="companyId">The company.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Sets the picker and the document the list was generated for; a list with a picker starts assigned, otherwise a draft.
    /// </summary>
    /// <param name="pickerUserId">The picker, if any.</param>
    /// <param name="originType">The origin document type.</param>
    /// <param name="originId">The origin document.</param>
    /// <param name="shortagesJson">The JSON of the shortages, or <see langword="null"/> when everything was covered.</param>
    public void Generate(Guid? pickerUserId, string? originType, Guid? originId, string? shortagesJson)
    {
        AssignedPickerUserId = pickerUserId;
        Status = pickerUserId is null ? Draft : Assigned;
        OriginDocumentType = originType;
        OriginDocumentId = originId;
        Shortages = shortagesJson;
    }

    /// <summary>
    /// Moves the list to "picking" while stops are pending, or completes it once all are closed.
    /// </summary>
    /// <param name="hasPending">Whether a stop is still pending.</param>
    /// <param name="at">The time.</param>
    public void Advance(bool hasPending, DateTime at)
    {
        Status = hasPending ? Picking : Completed;
        CompletedAt = hasPending ? CompletedAt : at;
    }

    /// <summary>
    /// Puts the list in a pick wave.
    /// </summary>
    /// <param name="pickWaveId">The wave.</param>
    public void AssignWave(Guid? pickWaveId) => PickWaveId = pickWaveId;

    /// <summary>
    /// Marks the list as shipped with a delivery note.
    /// </summary>
    /// <param name="deliveryNoteId">The delivery note.</param>
    /// <param name="at">The time of the shipment.</param>
    public void MarkShipped(Guid deliveryNoteId, DateTime at)
    {
        Status = Shipped;
        DeliveryNoteId = deliveryNoteId;
        ShippedAt = at;
    }

    /// <summary>
    /// Cancels the list.
    /// </summary>
    public void Cancel() => Status = Cancelled;
}
