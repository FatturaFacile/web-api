// <copyright file="DockDoor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// A dock door of a warehouse where inbound and outbound trucks are served, table "wms_dock_doors" (Laravel "WmsDockDoor").
/// </summary>
public sealed class DockDoor : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The longest code.</summary>
    public const int CodeMaxLength = 30;

    /// <summary>The longest name.</summary>
    public const int NameMaxLength = 120;

    /// <summary>The longest notes.</summary>
    public const int NotesMaxLength = 5000;

    /// <summary>
    /// Initializes a new instance of the <see cref="DockDoor"/> class.
    /// </summary>
    /// <param name="warehouseId">The warehouse the door belongs to.</param>
    /// <param name="code">The code, unique in the warehouse.</param>
    /// <param name="name">The name.</param>
    /// <param name="direction">The direction, see <see cref="WmsDockDirections"/>.</param>
    /// <param name="isActive">Whether the door is usable.</param>
    /// <param name="notes">The notes.</param>
    public DockDoor(Guid warehouseId, string code, string? name, string direction, bool isActive, string? notes)
    {
        WarehouseId = warehouseId;
        Code = string.Empty;
        Direction = WmsDockDirections.Both;
        Change(code, name, direction, isActive, notes);
    }

    /// <summary>Initializes a new instance of the <see cref="DockDoor"/> class for the persistence layer.</summary>
    private DockDoor()
    {
        Code = string.Empty;
        Direction = WmsDockDirections.Both;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the warehouse.</summary>
    public Guid WarehouseId { get; }

    /// <summary>Gets the code.</summary>
    public string Code { get; private set; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; private set; }

    /// <summary>Gets the direction.</summary>
    public string Direction { get; private set; }

    /// <summary>Gets a value indicating whether the door is usable.</summary>
    public bool IsActive { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Changes the door.</summary>
    /// <param name="code">The code.</param>
    /// <param name="name">The name.</param>
    /// <param name="direction">The direction.</param>
    /// <param name="isActive">Whether the door is usable.</param>
    /// <param name="notes">The notes.</param>
    /// <exception cref="ArgumentOutOfRangeException">The direction is unknown.</exception>
    public void Change(string code, string? name, string direction, bool isActive, string? notes)
    {
        Code = CatalogText.Required(code, CodeMaxLength, nameof(code));
        Name = CatalogText.Optional(name, NameMaxLength, nameof(name));
        Direction = WmsDockDirections.All.Contains(direction, StringComparer.Ordinal) ? direction : throw new ArgumentOutOfRangeException(nameof(direction), direction, "Unknown dock door direction.");
        IsActive = isActive;
        Notes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));
    }
}
