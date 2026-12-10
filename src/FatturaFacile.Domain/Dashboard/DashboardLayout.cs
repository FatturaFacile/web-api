// <copyright file="DashboardLayout.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Dashboard;

/// <summary>
/// The saved home dashboard of one user inside one company (table "dashboard_layouts").
/// </summary>
/// <param name="userId">The owner of the layout.</param>
/// <param name="name">The name of the layout.</param>
/// <param name="widgetsLayoutJson">The placements of the widgets, as a JSON array.</param>
public sealed class DashboardLayout(Guid userId, string name, string widgetsLayoutJson) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Longest layout name.</summary>
    public const int NameMaxLength = 100;

    /// <summary>The name of the layout nobody customised.</summary>
    public const string DefaultName = "Default Dashboard";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the owner of the layout.</summary>
    public Guid UserId { get; } = userId;

    /// <summary>Gets the name of the layout.</summary>
    public string Name { get; private set; } = CatalogText.Required(name, NameMaxLength, nameof(name));

    /// <summary>Gets a value indicating whether this is the layout shown when the user opens the dashboard.</summary>
    public bool IsDefault { get; } = true;

    /// <summary>Gets the placements of the widgets, as a JSON array.</summary>
    public string WidgetsLayoutJson { get; private set; } = widgetsLayoutJson ?? throw new ArgumentNullException(nameof(widgetsLayoutJson));

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Replaces the name and the placements.</summary>
    /// <param name="newName">The name.</param>
    /// <param name="newWidgetsLayoutJson">The placements, as a JSON array.</param>
    public void Replace(string newName, string newWidgetsLayoutJson)
    {
        ArgumentNullException.ThrowIfNull(newWidgetsLayoutJson);
        Name = CatalogText.Required(newName, NameMaxLength, nameof(newName));
        WidgetsLayoutJson = newWidgetsLayoutJson;
    }
}
