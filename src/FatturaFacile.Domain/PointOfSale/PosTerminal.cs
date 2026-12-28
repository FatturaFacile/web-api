// <copyright file="PosTerminal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PointOfSale;

/// <summary>A point of sale till (table "pos_terminals").</summary>
public sealed class PosTerminal : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, unique in the tenant.</summary>
    public string TerminalCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the warehouse the till sells from.</summary>
    public Guid? WarehouseId { get; set; }

    /// <summary>Gets or sets the company that issues the documents.</summary>
    public Guid? LegalEntityId { get; set; }

    /// <summary>Gets or sets the default price list.</summary>
    public Guid? PriceListId { get; set; }

    /// <summary>Gets or sets the fiscal device.</summary>
    public Guid? FiscalDeviceId { get; set; }

    /// <summary>Gets or sets a value indicating whether the till may sell offline.</summary>
    public bool OfflineEnabled { get; set; } = true;

    /// <summary>Gets or sets the fiscal jurisdiction.</summary>
    public string Jurisdiction { get; set; } = PosJurisdictions.Italy;

    /// <summary>Gets or sets the settings document (shortcuts, receipt layout, rounding, loyalty point value, denominations).</summary>
    public string? SettingsJson { get; set; }

    /// <summary>Gets or sets a value indicating whether the till is in use.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets the number of the last sale; it only grows, so sale numbers have no gaps.</summary>
    public int LastOrderNumber { get; set; }

    /// <summary>Gets or sets the number of the last Z report.</summary>
    public int LastReportNumber { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
