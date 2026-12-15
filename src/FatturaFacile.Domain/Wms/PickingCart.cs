// <copyright file="PickingCart.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// A picking cart with numbered compartments, table "wms_picking_carts" (Laravel "PickingCart").
/// </summary>
public sealed class PickingCart : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The longest code.</summary>
    public const int CodeMaxLength = 40;

    /// <summary>The longest barcode.</summary>
    public const int BarcodeMaxLength = 80;

    /// <summary>The longest notes.</summary>
    public const int NotesMaxLength = 5000;

    /// <summary>The most compartments a cart can have.</summary>
    public const int MaxSlots = 60;

    /// <summary>
    /// Initializes a new instance of the <see cref="PickingCart"/> class.
    /// </summary>
    /// <param name="warehouseId">The warehouse the cart belongs to.</param>
    /// <param name="code">The code.</param>
    /// <param name="barcode">The barcode; the code when empty.</param>
    /// <param name="slotCount">The number of compartments.</param>
    /// <param name="status">The status, see <see cref="WmsCartStatuses"/>.</param>
    /// <param name="notes">The notes.</param>
    public PickingCart(Guid warehouseId, string code, string? barcode, int slotCount, string status, string? notes)
    {
        WarehouseId = warehouseId;
        Code = string.Empty;
        Barcode = string.Empty;
        Status = WmsCartStatuses.Available;
        Change(code, barcode, slotCount, status, notes);
    }

    private PickingCart()
    {
        Code = string.Empty;
        Barcode = string.Empty;
        Status = WmsCartStatuses.Available;
    }

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <inheritdoc />
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the warehouse the cart belongs to.</summary>
    public Guid WarehouseId { get; }

    /// <summary>Gets the code.</summary>
    public string Code { get; private set; }

    /// <summary>Gets the barcode.</summary>
    public string Barcode { get; private set; }

    /// <summary>Gets the number of compartments.</summary>
    public int SlotCount { get; private set; }

    /// <summary>Gets the status.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; private set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc />
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Marks the cart as carrying a wave.</summary>
    public void Occupy() => Status = WmsCartStatuses.InUse;

    /// <summary>Gives the cart back after a wave; a cart out of service stays so.</summary>
    public void Vacate()
    {
        if (string.Equals(Status, WmsCartStatuses.InUse, StringComparison.Ordinal))
        {
            Status = WmsCartStatuses.Available;
        }
    }

    /// <summary>
    /// Replaces the editable values.
    /// </summary>
    /// <param name="code">The code.</param>
    /// <param name="barcode">The barcode; the code when empty.</param>
    /// <param name="slotCount">The number of compartments.</param>
    /// <param name="status">The status, see <see cref="WmsCartStatuses"/>.</param>
    /// <param name="notes">The notes.</param>
    /// <exception cref="ArgumentOutOfRangeException">The slot count is not between 1 and 60, or the status is unknown.</exception>
    public void Change(string code, string? barcode, int slotCount, string status, string? notes)
    {
        Code = CatalogText.Required(code, CodeMaxLength, nameof(code));
        Barcode = CatalogText.Optional(barcode, BarcodeMaxLength, nameof(barcode)) ?? Code;
        SlotCount = slotCount is >= 1 and <= MaxSlots ? slotCount : throw new ArgumentOutOfRangeException(nameof(slotCount), slotCount, "A cart has between 1 and 60 compartments.");
        Status = WmsCartStatuses.All.Contains(status, StringComparer.Ordinal) ? status : throw new ArgumentOutOfRangeException(nameof(status), status, "Unknown cart status.");
        Notes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));
    }
}
