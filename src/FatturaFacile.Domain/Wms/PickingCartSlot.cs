// <copyright file="PickingCartSlot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// One scannable compartment of a picking cart, table "wms_picking_cart_slots" (Laravel "PickingCartSlot").
/// </summary>
public sealed class PickingCartSlot : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The longest code.</summary>
    public const int CodeMaxLength = 50;

    /// <summary>The longest barcode.</summary>
    public const int BarcodeMaxLength = 90;

    /// <summary>
    /// Initializes a new instance of the <see cref="PickingCartSlot"/> class.
    /// </summary>
    /// <param name="pickingCartId">The cart the compartment belongs to.</param>
    /// <param name="slotNumber">The position of the compartment, from 1.</param>
    /// <param name="slotCode">The code of the compartment.</param>
    /// <param name="barcode">The barcode of the compartment.</param>
    public PickingCartSlot(Guid pickingCartId, int slotNumber, string slotCode, string barcode)
    {
        PickingCartId = pickingCartId;
        SlotNumber = slotNumber;
        SlotCode = string.Empty;
        Barcode = string.Empty;
        Relabel(slotCode, barcode);
    }

    private PickingCartSlot()
    {
        SlotCode = string.Empty;
        Barcode = string.Empty;
    }

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <inheritdoc />
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the cart the compartment belongs to.</summary>
    public Guid PickingCartId { get; }

    /// <summary>Gets the position of the compartment, from 1.</summary>
    public int SlotNumber { get; }

    /// <summary>Gets the code of the compartment.</summary>
    public string SlotCode { get; private set; }

    /// <summary>Gets the barcode of the compartment.</summary>
    public string Barcode { get; private set; }

    /// <summary>Gets the wave order the compartment is carrying, set by the picking workflow.</summary>
    public Guid? CurrentWaveOrderId { get; private set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc />
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Records which wave order the compartment carries.</summary>
    /// <param name="waveOrderId">The wave order, or null when the compartment is free.</param>
    public void Carry(Guid? waveOrderId) => CurrentWaveOrderId = waveOrderId;

    /// <summary>
    /// Replaces the code and the barcode.
    /// </summary>
    /// <param name="slotCode">The code of the compartment.</param>
    /// <param name="barcode">The barcode of the compartment.</param>
    public void Relabel(string slotCode, string barcode)
    {
        SlotCode = CatalogText.Required(slotCode, CodeMaxLength, nameof(slotCode));
        Barcode = CatalogText.Required(barcode, BarcodeMaxLength, nameof(barcode));
    }
}
