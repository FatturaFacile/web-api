// <copyright file="GoodsReceivingQcRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.GoodsReceiving;

/// <summary>
/// An incoming quality-control protocol of an item, an item category or a supplier (table "goods_receiving_qc_rules").
/// </summary>
/// <param name="scopeType">The scope (see <see cref="QcScopes"/>).</param>
/// <param name="scopeId">The record of the scope.</param>
public sealed class GoodsReceivingQcRule(string scopeType, Guid scopeId) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of the notes.</summary>
    public const int NotesMaxLength = 2000;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the scope.</summary>
    public string ScopeType { get; } = QcScopes.IsValid(scopeType)
        ? scopeType
        : throw new ArgumentOutOfRangeException(nameof(scopeType), scopeType, "Unknown quality-control scope.");

    /// <summary>Gets the record of the scope.</summary>
    public Guid ScopeId { get; } = scopeId;

    /// <summary>Gets a value indicating whether the goods of the scope need an incoming inspection.</summary>
    public bool IsRequired { get; private set; } = true;

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets whether the inspection is required and the notes.
    /// </summary>
    /// <param name="isRequired">Whether the inspection is required.</param>
    /// <param name="notes">The notes.</param>
    public void Set(bool isRequired, string? notes)
    {
        IsRequired = isRequired;
        Notes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));
    }
}
