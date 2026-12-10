// <copyright file="AiOptOut.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AiGovernance;

/// <summary>
/// The objection of a user or of a person of the registry (customer, supplier, employee) to the AI processing (table
/// "ai_opt_outs"). It is active until it is revoked; a revoked row stays as the evidence of the objection and of its withdrawal.
/// </summary>
public sealed class AiOptOut : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest reason.</summary>
    public const int ReasonMaxLength = 500;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the kind of the subject, one of <see cref="OptOutSubjectTypes"/>.</summary>
    public string SubjectType { get; set; } = OptOutSubjectTypes.User;

    /// <summary>Gets or sets the subject (a contact, a supplier or a user of the company).</summary>
    public Guid SubjectId { get; set; }

    /// <summary>Gets or sets why the subject objects.</summary>
    public string? Reason { get; set; }

    /// <summary>Gets or sets who registered the objection.</summary>
    public Guid? OptedOutBy { get; set; }

    /// <summary>Gets or sets when the objection started.</summary>
    public DateTime OptedOutAt { get; set; }

    /// <summary>Gets or sets when the objection was withdrawn.</summary>
    public DateTime? RevokedAt { get; set; }

    /// <summary>Gets or sets who withdrew the objection.</summary>
    public Guid? RevokedBy { get; set; }

    /// <summary>Gets a value indicating whether the objection is still in force.</summary>
    public bool IsActive => RevokedAt is null;

    /// <summary>Withdraws the objection; an objection that was already withdrawn keeps its first withdrawal.</summary>
    /// <param name="at">When.</param>
    /// <param name="by">Who.</param>
    /// <returns>True when the objection was active and is revoked now.</returns>
    public bool Revoke(DateTime at, Guid? by)
    {
        if (RevokedAt is not null)
        {
            return false;
        }

        RevokedAt = at;
        RevokedBy = by;
        return true;
    }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
