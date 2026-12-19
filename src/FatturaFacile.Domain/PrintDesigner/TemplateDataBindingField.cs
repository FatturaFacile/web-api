// <copyright file="TemplateDataBindingField.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>A data field a template can bind: a standard field (system) or a calculated field of a company.</summary>
public sealed class TemplateDataBindingField : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the document type the field applies to, or * for all of them.</summary>
    public string DocumentType { get; set; } = PrintBindingCatalog.AllDocuments;

    /// <summary>Gets or sets the path with its braces, for example {{Document.Number}}.</summary>
    public string FieldPath { get; set; } = string.Empty;

    /// <summary>Gets or sets the category.</summary>
    public string Category { get; set; } = "calculated";

    /// <summary>Gets or sets the key of the translated label.</summary>
    public string TranslationKey { get; set; } = string.Empty;

    /// <summary>Gets or sets the data type, see <see cref="PrintFieldDataTypes"/>.</summary>
    public string DataType { get; set; } = PrintFieldDataTypes.Text;

    /// <summary>Gets or sets the formula of a calculated field.</summary>
    public string? CalculationFormula { get; set; }

    /// <summary>Gets or sets the expression that decides whether the field is shown.</summary>
    public string? ConditionalVisibilityExpression { get; set; }

    /// <summary>Gets or sets the JSON formatting rule of the field.</summary>
    public string? LocalizedFormatRuleJson { get; set; }

    /// <summary>Gets or sets a value indicating whether the field is a standard (system) field.</summary>
    public bool IsSystem { get; set; }

    /// <summary>Gets the data path without braces.</summary>
    public string Path => PrintBindingText.Strip(FieldPath);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
