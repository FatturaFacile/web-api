// <copyright file="ClmContractObligation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Clm;

/// <summary>
/// An obligation a contract imposes (table "clm_contract_obligations"): a deliverable, a certificate renewal, a price review.
/// </summary>
/// <param name="contractId">The contract.</param>
/// <param name="title">The title.</param>
/// <param name="obligationType">The kind of obligation, see <see cref="ClmObligationTypes"/>.</param>
/// <param name="dueDate">The due day.</param>
/// <param name="status">The state, see <see cref="ClmObligationStatuses"/>.</param>
public sealed class ClmContractObligation(Guid contractId, string title, string obligationType, DateOnly dueDate, string status = ClmObligationStatuses.Pending)
    : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Longest title.</summary>
    public const int TitleMaxLength = 255;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the contract.</summary>
    public Guid ContractId { get; } = contractId;

    /// <summary>Gets the title.</summary>
    public string Title { get; } = CatalogText.Required(title, TitleMaxLength, nameof(title));

    /// <summary>Gets the description.</summary>
    public string? Description { get; }

    /// <summary>Gets the kind of obligation.</summary>
    public string ObligationType { get; } = Known(obligationType, ClmObligationTypes.All, nameof(obligationType));

    /// <summary>Gets the user in charge.</summary>
    public Guid? OwnerUserId { get; private set; }

    /// <summary>Gets the due day.</summary>
    public DateOnly DueDate { get; } = dueDate;

    /// <summary>Gets the recurrence rule (an iCal RRULE).</summary>
    public string? RecurrenceRule { get; }

    /// <summary>Gets the state.</summary>
    public string Status { get; } = Known(status, ClmObligationStatuses.All, nameof(status));

    /// <summary>Gets when the obligation was completed or waived.</summary>
    public DateTime? CompletedAt { get; }

    /// <summary>Gets the user who completed or waived the obligation.</summary>
    public Guid? CompletedByUserId { get; }

    /// <summary>Gets the evidence document.</summary>
    public Guid? EvidenceDocumentId { get; }

    /// <summary>Gets when the overdue notification was sent.</summary>
    public DateTime? OverdueNotifiedAt { get; }

    /// <summary>Gets the notes written when the obligation was closed.</summary>
    public string? CompletionNotes { get; }

    /// <summary>Gets the obligation this one recurs from.</summary>
    public Guid? ParentObligationId { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Assigns the user in charge.</summary>
    /// <param name="ownerId">The user, or null.</param>
    public void AssignOwner(Guid? ownerId) => OwnerUserId = ownerId;

    private static string Known(string value, IReadOnlyList<string> allowed, string parameterName) =>
        allowed.Contains(value, StringComparer.Ordinal) ? value : throw new ArgumentOutOfRangeException(parameterName, value, "The value is not accepted.");
}
