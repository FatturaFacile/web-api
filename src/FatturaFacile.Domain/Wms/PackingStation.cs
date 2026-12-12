// <copyright file="PackingStation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// A packing workbench with its scale and printers, table "wms_packing_stations" (Laravel "PackingStation").
/// </summary>
public sealed class PackingStation : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The longest code.</summary>
    public const int CodeMaxLength = 40;

    /// <summary>The longest name.</summary>
    public const int NameMaxLength = 120;

    /// <summary>The longest scale endpoint.</summary>
    public const int EndpointMaxLength = 255;

    /// <summary>The longest printer name.</summary>
    public const int PrinterMaxLength = 120;

    /// <summary>
    /// Initializes a new instance of the <see cref="PackingStation"/> class.
    /// </summary>
    /// <param name="warehouseId">The warehouse the station belongs to.</param>
    /// <param name="code">The code.</param>
    /// <param name="name">The name.</param>
    /// <param name="scale">The scale mode, see <see cref="WmsScaleModes"/>, and its network endpoint.</param>
    /// <param name="printers">The label and document printers.</param>
    /// <param name="isActive">Whether the station is usable.</param>
    public PackingStation(Guid warehouseId, string code, string name, (string Mode, string? Endpoint) scale, (string? Label, string? Document) printers, bool isActive)
    {
        WarehouseId = warehouseId;
        Code = string.Empty;
        Name = string.Empty;
        ScaleMode = WmsScaleModes.Manual;
        Change(code, name, scale, printers, isActive);
    }

    private PackingStation()
    {
        Code = string.Empty;
        Name = string.Empty;
        ScaleMode = WmsScaleModes.Manual;
    }

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <inheritdoc />
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the warehouse the station belongs to.</summary>
    public Guid WarehouseId { get; }

    /// <summary>Gets the code.</summary>
    public string Code { get; private set; }

    /// <summary>Gets the name.</summary>
    public string Name { get; private set; }

    /// <summary>Gets the scale mode.</summary>
    public string ScaleMode { get; private set; }

    /// <summary>Gets the "host:port" of the network scale.</summary>
    public string? ScaleEndpoint { get; private set; }

    /// <summary>Gets the last weight read from the scale in kilograms.</summary>
    public decimal? LastScaleWeightKg { get; private set; }

    /// <summary>Gets when the last weight was read.</summary>
    public DateTime? LastScaleAt { get; private set; }

    /// <summary>Gets the name of the label printer.</summary>
    public string? LabelPrinterName { get; private set; }

    /// <summary>Gets the name of the document printer.</summary>
    public string? DocPrinterName { get; private set; }

    /// <summary>Gets a value indicating whether the station is usable.</summary>
    public bool IsActive { get; private set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc />
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Replaces the editable values.
    /// </summary>
    /// <param name="code">The code.</param>
    /// <param name="name">The name.</param>
    /// <param name="scale">The scale mode, see <see cref="WmsScaleModes"/>, and its network endpoint.</param>
    /// <param name="printers">The label and document printers.</param>
    /// <param name="isActive">Whether the station is usable.</param>
    /// <exception cref="ArgumentOutOfRangeException">The scale mode is unknown.</exception>
    public void Change(string code, string name, (string Mode, string? Endpoint) scale, (string? Label, string? Document) printers, bool isActive)
    {
        Code = CatalogText.Required(code, CodeMaxLength, nameof(code));
        Name = CatalogText.Required(name, NameMaxLength, nameof(name));
        ScaleMode = WmsScaleModes.All.Contains(scale.Mode, StringComparer.Ordinal) ? scale.Mode : throw new ArgumentOutOfRangeException(nameof(scale), scale.Mode, "Unknown scale mode.");
        ScaleEndpoint = CatalogText.Optional(scale.Endpoint, EndpointMaxLength, nameof(scale));
        LabelPrinterName = CatalogText.Optional(printers.Label, PrinterMaxLength, nameof(printers));
        DocPrinterName = CatalogText.Optional(printers.Document, PrinterMaxLength, nameof(printers));
        IsActive = isActive;
    }

    /// <summary>
    /// Stores the weight read from the scale.
    /// </summary>
    /// <param name="weightKg">The weight in kilograms.</param>
    /// <param name="readAt">When the weight was read, in UTC.</param>
    public void RecordScale(decimal weightKg, DateTime readAt)
    {
        LastScaleWeightKg = Math.Round(weightKg, 3, MidpointRounding.AwayFromZero);
        LastScaleAt = readAt;
    }
}
