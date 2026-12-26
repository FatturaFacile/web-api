// <copyright file="CustomFieldValue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CustomFields;

/// <summary>
/// The value of one custom field of one record. The text and number columns repeat the JSON value in a shape every
/// database can filter and sort. A cleared value is removed, so a record has at most one row per key.
/// </summary>
public sealed class CustomFieldValue : IEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid Id { get; private set; } = Guid.CreateVersion7();

    /// <summary>Gets the company (tenant) that owns the value.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the entity of the record (see <see cref="CustomFieldEntities"/>).</summary>
    public string EntityType { get; set; } = string.Empty;

    /// <summary>Gets or sets the record.</summary>
    public Guid RecordId { get; set; }

    /// <summary>Gets or sets the key of the field.</summary>
    public string FieldKey { get; set; } = string.Empty;

    /// <summary>Gets or sets the value as JSON.</summary>
    public string ValueJson { get; set; } = string.Empty;

    /// <summary>Gets or sets the value as text; the items of a list are each enclosed by line feeds.</summary>
    public string? TextValue { get; set; }

    /// <summary>Gets or sets the value as a number, when it is one.</summary>
    public double? NumberValue { get; set; }

    /// <inheritdoc/>
    public void EnsureIdentity()
    {
        if (Id == Guid.Empty)
        {
            Id = Guid.CreateVersion7();
        }
    }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
