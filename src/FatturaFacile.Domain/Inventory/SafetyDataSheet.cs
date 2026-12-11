// <copyright file="SafetyDataSheet.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// The safety data sheet of a product in one language (table "safety_data_sheets"); its files are kept as numbered revisions.
/// </summary>
/// <param name="productId">The product.</param>
/// <param name="language">The language code (at most 5 characters, unique per product).</param>
/// <param name="title">The title (at most 200 characters).</param>
public sealed class SafetyDataSheet(Guid productId, string language, string title) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the language code.
    /// </summary>
    public const int LanguageMaxLength = 5;

    /// <summary>
    /// The maximum length of the title.
    /// </summary>
    public const int TitleMaxLength = 200;

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the product.
    /// </summary>
    public Guid ProductId { get; } = productId;

    /// <summary>
    /// Gets the language code.
    /// </summary>
    public string Language { get; } = language;

    /// <summary>
    /// Gets the title.
    /// </summary>
    public string Title { get; } = title;

    /// <summary>
    /// Gets the current revision, if any file was uploaded.
    /// </summary>
    public Guid? CurrentVersionId { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Makes a revision the current one.
    /// </summary>
    /// <param name="versionId">The revision.</param>
    public void MakeCurrent(Guid versionId) => CurrentVersionId = versionId;
}
