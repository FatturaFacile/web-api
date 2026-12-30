// <copyright file="IntercompanyManualAdjustment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Intercompany;

/// <summary>
/// A manual consolidation adjustment on a run, kept apart from the run snapshot: a balanced set of lines with a reference and a
/// reason. It is voided, never removed.
/// </summary>
public sealed class IntercompanyManualAdjustment : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant that owns the group.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the consolidation run.</summary>
    public Guid RunId { get; set; }

    /// <summary>Gets or sets the document reference.</summary>
    public string Reference { get; set; } = string.Empty;

    /// <summary>Gets or sets the reason.</summary>
    public string Reason { get; set; } = string.Empty;

    /// <summary>Gets or sets the status: active or void.</summary>
    public string Status { get; set; } = IntercompanyVocabulary.Active;

    /// <summary>Gets or sets the total of the debits (equal to the credits).</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the lines as a JSON array of <see cref="IntercompanyManualLine"/>.</summary>
    public string Lines { get; set; } = "[]";

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
