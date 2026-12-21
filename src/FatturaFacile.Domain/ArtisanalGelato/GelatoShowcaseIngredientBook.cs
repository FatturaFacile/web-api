// <copyright file="GelatoShowcaseIngredientBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ArtisanalGelato;

/// <summary>
/// A published multi-language showcase ingredient and allergen book snapshot ("gelato_showcase_ingredient_books").
/// </summary>
public sealed class GelatoShowcaseIngredientBook : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the showcase location key (e.g. "main").</summary>
    public string LocationKey { get; set; } = "main";

    /// <summary>Gets or sets the regulatory jurisdiction ("IT" or "CH").</summary>
    public string Jurisdiction { get; set; } = "IT";

    /// <summary>Gets or sets the monotonically increasing book version per location.</summary>
    public int Version { get; set; }

    /// <summary>Gets or sets the localized book payload JSON keyed by "it", "de", "fr", "en".</summary>
    public string PayloadJson { get; set; } = "{}";

    /// <summary>Gets or sets the publication UTC timestamp.</summary>
    public DateTimeOffset PublishedAt { get; set; }

    /// <summary>Gets or sets the publishing user identifier.</summary>
    public Guid? PublishedBy { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
