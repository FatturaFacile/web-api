// <copyright file="RecordTranslation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Platform;

/// <summary>The translation of one text field of a master data record (table "record_translations").</summary>
public sealed class RecordTranslation : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RecordTranslation"/> class.
    /// </summary>
    /// <param name="resource">The resource, see <see cref="TranslatableResources"/>.</param>
    /// <param name="recordId">The record.</param>
    /// <param name="locale">The locale code.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The translated text.</param>
    public RecordTranslation(string resource, Guid recordId, string locale, string field, string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(resource);
        ArgumentOutOfRangeException.ThrowIfEqual(recordId, Guid.Empty);
        ArgumentException.ThrowIfNullOrWhiteSpace(locale);
        ArgumentException.ThrowIfNullOrWhiteSpace(field);
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        Resource = resource;
        RecordId = recordId;
        Locale = locale;
        Field = field;
        Value = value;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the resource.</summary>
    public string Resource { get; }

    /// <summary>Gets the record.</summary>
    public Guid RecordId { get; }

    /// <summary>Gets the locale code.</summary>
    public string Locale { get; }

    /// <summary>Gets the field.</summary>
    public string Field { get; }

    /// <summary>Gets the translated text.</summary>
    public string Value { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Changes the text.</summary>
    /// <param name="value">The text.</param>
    public void ChangeValue(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        Value = value;
    }
}
