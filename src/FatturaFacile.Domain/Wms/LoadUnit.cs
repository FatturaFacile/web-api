// <copyright file="LoadUnit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// A pallet, carton or other container that carries goods through the warehouse, table "wms_load_units" (Laravel "WmsLoadUnit"). It has a
/// license plate number (LPN) and an SSCC-18 and can be nested in another unit.
/// </summary>
public sealed class LoadUnit : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity, IOptimisticallyLocked
{
    /// <summary>The longest license plate number.</summary>
    public const int LpnMaxLength = 40;

    /// <summary>The length of an SSCC.</summary>
    public const int SsccLength = 18;

    /// <summary>The longest seal number.</summary>
    public const int SealNumberMaxLength = 60;

    /// <summary>The longest notes.</summary>
    public const int NotesMaxLength = 5000;

    /// <summary>
    /// Initializes a new instance of the <see cref="LoadUnit"/> class, created and empty.
    /// </summary>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="binId">The bin the unit stands in.</param>
    /// <param name="identity">The license plate number and the SSCC.</param>
    /// <param name="containerType">The container type, see <see cref="WmsContainerTypes"/>.</param>
    /// <param name="dimensions">The weight and size limits.</param>
    /// <exception cref="ArgumentOutOfRangeException">The container type is unknown or the SSCC is not 18 digits.</exception>
    public LoadUnit(Guid warehouseId, Guid? binId, LoadUnitIdentity identity, string containerType, LoadUnitDimensions dimensions)
    {
        ArgumentNullException.ThrowIfNull(identity);
        ArgumentNullException.ThrowIfNull(dimensions);
        WarehouseId = warehouseId;
        BinId = binId;
        Lpn = CatalogText.Required(identity.Lpn, LpnMaxLength, nameof(identity));
        Sscc = identity.Sscc is { Length: SsccLength } sscc && sscc.All(char.IsAsciiDigit)
            ? sscc
            : throw new ArgumentOutOfRangeException(nameof(identity), identity.Sscc, "An SSCC has 18 digits.");
        ContainerType = WmsContainerTypes.All.Contains(containerType, StringComparer.Ordinal)
            ? containerType
            : throw new ArgumentOutOfRangeException(nameof(containerType), containerType, "The container type is unknown.");
        TareWeightKg = dimensions.TareWeightKg;
        MaxWeightKg = dimensions.MaxWeightKg;
        LengthCm = dimensions.LengthCm;
        WidthCm = dimensions.WidthCm;
        HeightCm = dimensions.HeightCm;
        Status = WmsLoadUnitStatuses.Created;
    }

    /// <summary>Initializes a new instance of the <see cref="LoadUnit"/> class for the persistence layer.</summary>
    private LoadUnit()
    {
        Lpn = string.Empty;
        ContainerType = WmsContainerTypes.EuroPallet;
        Status = WmsLoadUnitStatuses.Created;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <inheritdoc/>
    public int LockVersion { get; }

    /// <summary>Gets the warehouse.</summary>
    public Guid WarehouseId { get; }

    /// <summary>Gets the bin the unit stands in.</summary>
    public Guid? BinId { get; private set; }

    /// <summary>Gets the unit this one is nested in.</summary>
    public Guid? ParentLoadUnitId { get; private set; }

    /// <summary>Gets the license plate number.</summary>
    public string Lpn { get; }

    /// <summary>Gets the SSCC-18.</summary>
    public string? Sscc { get; }

    /// <summary>Gets the container type, see <see cref="WmsContainerTypes"/>.</summary>
    public string ContainerType { get; }

    /// <summary>Gets the status, see <see cref="WmsLoadUnitStatuses"/>.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the weight (kg) of the empty container.</summary>
    public decimal TareWeightKg { get; }

    /// <summary>Gets the most (kg) the loaded unit may weigh.</summary>
    public decimal? MaxWeightKg { get; private set; }

    /// <summary>Gets the length (cm).</summary>
    public decimal? LengthCm { get; private set; }

    /// <summary>Gets the width (cm).</summary>
    public decimal? WidthCm { get; private set; }

    /// <summary>Gets the height (cm).</summary>
    public decimal? HeightCm { get; private set; }

    /// <summary>Gets the seal number.</summary>
    public string? SealNumber { get; private set; }

    /// <summary>Gets a value indicating whether the unit holds hazardous goods.</summary>
    public bool IsHazmat { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; private set; }

    /// <summary>Gets when the unit was sealed.</summary>
    public DateTime? SealedAt { get; private set; }

    /// <summary>Gets when the unit was shipped.</summary>
    public DateTime? ShippedAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Marks a created unit as open: it holds goods or units.</summary>
    public void Open()
    {
        if (string.Equals(Status, WmsLoadUnitStatuses.Created, StringComparison.Ordinal))
        {
            Status = WmsLoadUnitStatuses.Open;
        }
    }

    /// <summary>Seals the unit.</summary>
    /// <param name="sealNumber">The seal number.</param>
    /// <param name="at">The time.</param>
    public void Seal(string? sealNumber, DateTime at)
    {
        SealNumber = CatalogText.Optional(sealNumber, SealNumberMaxLength, nameof(sealNumber));
        SealedAt = at;
        Status = WmsLoadUnitStatuses.Sealed;
    }

    /// <summary>Breaks the seal.</summary>
    public void Reopen()
    {
        SealNumber = null;
        SealedAt = null;
        Status = WmsLoadUnitStatuses.Open;
    }

    /// <summary>Declares the unit damaged.</summary>
    /// <param name="notes">The notes that replace the current ones, if any.</param>
    public void MarkDamaged(string? notes)
    {
        Notes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes)) ?? Notes;
        Status = WmsLoadUnitStatuses.Damaged;
    }

    /// <summary>Marks the unit merged away: it holds nothing and stands nowhere.</summary>
    public void Consume()
    {
        BinId = null;
        ParentLoadUnitId = null;
        Status = WmsLoadUnitStatuses.Consumed;
    }

    /// <summary>Marks the unit gone with a shipment.</summary>
    /// <param name="at">The dispatch time.</param>
    public void Ship(DateTime at)
    {
        BinId = null;
        ShippedAt = at;
        Status = WmsLoadUnitStatuses.Shipped;
    }

    /// <summary>Nests the unit in a carrier, or takes it out.</summary>
    /// <param name="parentId">The carrier, null to unnest.</param>
    public void NestIn(Guid? parentId) => ParentLoadUnitId = parentId;

    /// <summary>Places the unit in a bin.</summary>
    /// <param name="binId">The bin.</param>
    public void MoveTo(Guid binId) => BinId = binId;

    /// <summary>Changes the status.</summary>
    /// <param name="status">The status, see <see cref="WmsLoadUnitStatuses"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The status is unknown.</exception>
    public void ChangeStatus(string status) =>
        Status = WmsLoadUnitStatuses.All.Contains(status, StringComparer.Ordinal) ? status : throw new ArgumentOutOfRangeException(nameof(status), status, "Unknown load unit status.");

    /// <summary>Marks the unit as holding hazardous goods or not and sets its notes.</summary>
    /// <param name="isHazmat">Whether the unit holds hazardous goods.</param>
    /// <param name="notes">The notes.</param>
    public void Describe(bool isHazmat, string? notes)
    {
        IsHazmat = isHazmat;
        Notes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));
    }
}
