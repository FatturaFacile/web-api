// <copyright file="ReturnReasonCode.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Returns;

/// <summary>
/// A reason a customer or the company gives for a return (table "returns_reason_codes"). A code in use is deactivated, never
/// deleted.
/// </summary>
/// <param name="code">The code: lowercase letters, digits and underscores.</param>
/// <param name="label">The label.</param>
public sealed class ReturnReasonCode(string code, string label) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of the code.</summary>
    public const int CodeMaxLength = 40;

    /// <summary>The maximum length of the label.</summary>
    public const int LabelMaxLength = 120;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the code, fixed once created.</summary>
    public string Code { get; } = CatalogText.Required(code, CodeMaxLength, nameof(code));

    /// <summary>Gets the label.</summary>
    public string Label { get; private set; } = CatalogText.Required(label, LabelMaxLength, nameof(label));

    /// <summary>Gets a value indicating whether the reason is a defect of the goods.</summary>
    public bool IsDefect { get; private set; }

    /// <summary>Gets a value indicating whether a new return can use the code.</summary>
    public bool IsActive { get; private set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the label and the flags.
    /// </summary>
    /// <param name="newLabel">The new label.</param>
    /// <param name="isDefect">Whether the reason is a defect.</param>
    /// <param name="isActive">Whether the code can be used.</param>
    public void Set(string newLabel, bool isDefect, bool isActive)
    {
        Label = CatalogText.Required(newLabel, LabelMaxLength, nameof(newLabel));
        IsDefect = isDefect;
        IsActive = isActive;
    }

    /// <summary>
    /// Stops new returns from using the code.
    /// </summary>
    public void Deactivate() => IsActive = false;
}
