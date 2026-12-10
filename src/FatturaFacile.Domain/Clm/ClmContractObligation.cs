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
    public string Title { get; private set; } = CatalogText.Required(title, TitleMaxLength, nameof(title));

    /// <summary>Gets the description.</summary>
    public string? Description { get; private set; }

    /// <summary>Gets the kind of obligation.</summary>
    public string ObligationType { get; private set; } = Known(obligationType, ClmObligationTypes.All, nameof(obligationType));

    /// <summary>Gets the user in charge.</summary>
    public Guid? OwnerUserId { get; private set; }

    /// <summary>Gets the due day.</summary>
    public DateOnly DueDate { get; private set; } = dueDate;

    /// <summary>Gets the recurrence rule (an iCal RRULE).</summary>
    public string? RecurrenceRule { get; private set; }

    /// <summary>Gets the state.</summary>
    public string Status { get; private set; } = Known(status, ClmObligationStatuses.All, nameof(status));

    /// <summary>Gets when the obligation was completed or waived.</summary>
    public DateTime? CompletedAt { get; private set; }

    /// <summary>Gets the user who completed or waived the obligation.</summary>
    public Guid? CompletedByUserId { get; private set; }

    /// <summary>Gets the evidence document.</summary>
    public Guid? EvidenceDocumentId { get; private set; }

    /// <summary>Gets when the overdue notification was sent.</summary>
    public DateTime? OverdueNotifiedAt { get; }

    /// <summary>Gets the notes written when the obligation was closed.</summary>
    public string? CompletionNotes { get; private set; }

    /// <summary>Gets the obligation this one recurs from.</summary>
    public Guid? ParentObligationId { get; private set; }

    /// <summary>Gets a value indicating whether the obligation was completed or waived.</summary>
    public bool IsClosed => string.Equals(Status, ClmObligationStatuses.Completed, StringComparison.Ordinal) || string.Equals(Status, ClmObligationStatuses.Waived, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Assigns the user in charge.</summary>
    /// <param name="ownerId">The user, or null.</param>
    public void AssignOwner(Guid? ownerId) => OwnerUserId = ownerId;

    /// <summary>Sets the description and the recurrence rule of a new obligation.</summary>
    /// <param name="newDescription">The description, or null.</param>
    /// <param name="newRecurrenceRule">The recurrence rule, or null.</param>
    public void Describe(string? newDescription, string? newRecurrenceRule)
    {
        Description = newDescription;
        RecurrenceRule = newRecurrenceRule;
    }

    /// <summary>Changes the fields that are given; a null value keeps the stored one (the legacy "array_filter").</summary>
    /// <param name="newTitle">The title, or null.</param>
    /// <param name="newDescription">The description, or null.</param>
    /// <param name="newObligationType">The kind of obligation, or null.</param>
    /// <param name="newDueDate">The due day, or null.</param>
    /// <param name="newRecurrenceRule">The recurrence rule, or null.</param>
    /// <param name="newStatus">The state, or null.</param>
    public void Revise(string? newTitle, string? newDescription, string? newObligationType, DateOnly? newDueDate, string? newRecurrenceRule, string? newStatus)
    {
        Title = newTitle is null ? Title : CatalogText.Required(newTitle, TitleMaxLength, nameof(newTitle));
        Description = newDescription ?? Description;
        ObligationType = newObligationType is null ? ObligationType : Known(newObligationType, ClmObligationTypes.All, nameof(newObligationType));
        DueDate = newDueDate ?? DueDate;
        RecurrenceRule = newRecurrenceRule ?? RecurrenceRule;
        Status = newStatus is null ? Status : Known(newStatus, ClmObligationStatuses.All, nameof(newStatus));
    }

    /// <summary>Closes the obligation as completed or waived.</summary>
    /// <param name="closingStatus">"Completed" or "Waived".</param>
    /// <param name="at">When it was closed.</param>
    /// <param name="by">Who closed it.</param>
    /// <param name="evidenceId">The evidence document, or null.</param>
    /// <param name="notes">The closing notes, or null.</param>
    public void Close(string closingStatus, DateTime at, Guid? by, Guid? evidenceId, string? notes)
    {
        Status = Known(closingStatus, [ClmObligationStatuses.Completed, ClmObligationStatuses.Waived], nameof(closingStatus));
        CompletedAt = at;
        CompletedByUserId = by;
        EvidenceDocumentId = evidenceId;
        CompletionNotes = notes;
    }

    /// <summary>Builds the next occurrence of a recurring obligation: a pending copy that points back to this one.</summary>
    /// <param name="nextDueDate">The due day of the new occurrence.</param>
    /// <returns>The new, not yet saved obligation.</returns>
    public ClmContractObligation SpawnNext(DateOnly nextDueDate)
    {
        var next = new ClmContractObligation(ContractId, Title, ObligationType, nextDueDate)
        {
            Description = Description,
            RecurrenceRule = RecurrenceRule,
            ParentObligationId = Id,
        };
        next.AssignTenant(TenantId);
        next.AssignOwner(OwnerUserId);
        return next;
    }

    private static string Known(string value, IReadOnlyList<string> allowed, string parameterName) =>
        allowed.Contains(value, StringComparer.Ordinal) ? value : throw new ArgumentOutOfRangeException(parameterName, value, "The value is not accepted.");
}
