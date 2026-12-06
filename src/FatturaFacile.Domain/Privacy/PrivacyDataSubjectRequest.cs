// <copyright file="PrivacyDataSubjectRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// The request of a data subject (table "privacy_data_subject_requests"). Workflow: received, identity verified, in
/// progress, then completed or rejected; an erasure executed in one step ends completed or partially completed under a
/// legal hold.
/// </summary>
/// <param name="requestType">The type, one of <see cref="PrivacyRequestTypes.All"/>.</param>
/// <param name="subjectType">The kind of subject.</param>
/// <param name="subjectId">The subject.</param>
/// <param name="deadlineAt">The statutory deadline (UTC).</param>
public sealed class PrivacyDataSubjectRequest(string requestType, string subjectType, Guid subjectId, DateTime deadlineAt) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of a free text.
    /// </summary>
    public const int NoteMaxLength = 2000;

    /// <summary>
    /// The maximum length of the response summary.
    /// </summary>
    public const int ResponseMaxLength = 4000;

    /// <summary>
    /// The maximum length of the requester reference.
    /// </summary>
    public const int ReferenceMaxLength = 120;

    /// <summary>
    /// The maximum length of the identity verification method.
    /// </summary>
    public const int MethodMaxLength = 60;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the request type.
    /// </summary>
    public string RequestType { get; } = requestType;

    /// <summary>
    /// Gets the regulation the request refers to.
    /// </summary>
    public string Regulation { get; private set; } = PrivacyRegulations.Nlpd;

    /// <summary>
    /// Gets the kind of subject.
    /// </summary>
    public string SubjectType { get; } = subjectType;

    /// <summary>
    /// Gets the subject.
    /// </summary>
    public Guid SubjectId { get; } = subjectId;

    /// <summary>
    /// Gets the status.
    /// </summary>
    public string Status { get; private set; } = PrivacyRequestStatuses.Received;

    /// <summary>
    /// Gets the statutory deadline.
    /// </summary>
    public DateTime DeadlineAt { get; } = deadlineAt;

    /// <summary>
    /// Gets the length of the answer period the deadline was computed with.
    /// </summary>
    public int? DeadlineDays { get; private set; }

    /// <summary>
    /// Gets the extended deadline.
    /// </summary>
    public DateTime? ExtendedUntil { get; private set; }

    /// <summary>
    /// Gets the reason of the extension.
    /// </summary>
    public string? ExtensionReason { get; private set; }

    /// <summary>
    /// Gets the legal holds found by the erasure (a JSON array).
    /// </summary>
    public JsonElement? LegalHolds { get; private set; }

    /// <summary>
    /// Gets the summary of the erasure (a JSON object).
    /// </summary>
    public JsonElement? ErasureSummary { get; private set; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets the reference the requester used.
    /// </summary>
    public string? RequesterReference { get; private set; }

    /// <summary>
    /// Gets the user that handles the request.
    /// </summary>
    public Guid? HandledBy { get; private set; }

    /// <summary>
    /// Gets when the identity was verified.
    /// </summary>
    public DateTime? IdentityVerifiedAt { get; private set; }

    /// <summary>
    /// Gets the user that verified the identity.
    /// </summary>
    public Guid? IdentityVerifiedBy { get; private set; }

    /// <summary>
    /// Gets the method used to verify the identity.
    /// </summary>
    public string? IdentityVerificationMethod { get; private set; }

    /// <summary>
    /// Gets when the work started.
    /// </summary>
    public DateTime? InProgressAt { get; private set; }

    /// <summary>
    /// Gets when the request was rejected.
    /// </summary>
    public DateTime? RejectedAt { get; private set; }

    /// <summary>
    /// Gets the reason of the rejection.
    /// </summary>
    public string? RejectionReason { get; private set; }

    /// <summary>
    /// Gets when the request was closed.
    /// </summary>
    public DateTime? CompletedAt { get; private set; }

    /// <summary>
    /// Gets the written response.
    /// </summary>
    public string? ResponseSummary { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the request is closed.
    /// </summary>
    public bool IsClosed => PrivacyRequestStatuses.IsClosed(Status);

    /// <summary>
    /// Gets the deadline in force: the extended one when the request was extended.
    /// </summary>
    public DateTime EffectiveDeadline => ExtendedUntil is { } extended && extended > DeadlineAt ? extended : DeadlineAt;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the registration details.
    /// </summary>
    /// <param name="regulation">The regulation, "nLPD" when <see langword="null"/>.</param>
    /// <param name="deadlineDays">The answer period used for the deadline.</param>
    /// <param name="requesterReference">The reference the requester used.</param>
    /// <param name="notes">The notes.</param>
    /// <param name="handledBy">The handling user.</param>
    public void Register(string? regulation, int deadlineDays, string? requesterReference, string? notes, Guid? handledBy)
    {
        Regulation = regulation ?? PrivacyRegulations.Nlpd;
        DeadlineDays = deadlineDays;
        RequesterReference = CatalogText.Optional(requesterReference, ReferenceMaxLength, nameof(requesterReference));
        Notes = CatalogText.Optional(notes, NoteMaxLength, nameof(notes));
        HandledBy = handledBy;
    }

    /// <summary>
    /// Gets whether the request is open and past its deadline.
    /// </summary>
    /// <param name="now">The current time (UTC).</param>
    /// <returns><see langword="true"/> when overdue.</returns>
    public bool IsOverdue(DateTime now) => !IsClosed && EffectiveDeadline < now;

    /// <summary>
    /// Gets the whole days left to the deadline in force (negative when overdue), <see langword="null"/> once closed.
    /// </summary>
    /// <param name="now">The current time (UTC).</param>
    /// <returns>The days.</returns>
    public int? DaysRemaining(DateTime now) => IsClosed ? null : (int)Math.Floor((EffectiveDeadline - now).TotalSeconds / 86400d);

    /// <summary>
    /// Verifies the identity of the requester.
    /// </summary>
    /// <param name="method">The method used.</param>
    /// <param name="actor">The verifying user.</param>
    /// <param name="now">The current time (UTC).</param>
    /// <exception cref="PrivacyWorkflowException">The request is not received.</exception>
    public void VerifyIdentity(string method, Guid? actor, DateTime now)
    {
        Require(PrivacyRequestStatuses.Received);
        IdentityVerifiedAt = now;
        IdentityVerifiedBy = actor;
        IdentityVerificationMethod = CatalogText.Required(method, MethodMaxLength, nameof(method));
        HandledBy = actor ?? HandledBy;
        Status = PrivacyRequestStatuses.IdentityVerified;
    }

    /// <summary>
    /// Starts the work on the request.
    /// </summary>
    /// <param name="now">The current time (UTC).</param>
    /// <exception cref="PrivacyWorkflowException">The identity is not verified.</exception>
    public void Start(DateTime now)
    {
        Require(PrivacyRequestStatuses.IdentityVerified);
        InProgressAt = now;
        Status = PrivacyRequestStatuses.InProgress;
    }

    /// <summary>
    /// Rejects the request, with the reason communicated to the data subject.
    /// </summary>
    /// <param name="reason">The reason.</param>
    /// <param name="now">The current time (UTC).</param>
    /// <exception cref="PrivacyWorkflowException">The request is closed.</exception>
    public void Reject(string reason, DateTime now)
    {
        Require(PrivacyRequestStatuses.Received, PrivacyRequestStatuses.IdentityVerified, PrivacyRequestStatuses.InProgress);
        RejectedAt = now;
        RejectionReason = CatalogText.Required(reason, NoteMaxLength, nameof(reason));
        CompletedAt = now;
        Status = PrivacyRequestStatuses.Rejected;
    }

    /// <summary>
    /// Extends the deadline once, with a reason.
    /// </summary>
    /// <param name="days">The days to add to the deadline, up to <see cref="PrivacyDeadlines.MaxExtensionDays"/>.</param>
    /// <param name="reason">The reason.</param>
    /// <exception cref="PrivacyWorkflowException">The request is closed, was already extended or the days are out of range.</exception>
    public void Extend(int days, string reason)
    {
        if (days is < 1 or > PrivacyDeadlines.MaxExtensionDays)
        {
            throw new PrivacyWorkflowException($"The extension must be between 1 and {PrivacyDeadlines.MaxExtensionDays} days.");
        }

        if (IsClosed)
        {
            throw new PrivacyWorkflowException("A closed request cannot be extended.");
        }

        if (ExtendedUntil is not null)
        {
            throw new PrivacyWorkflowException("The deadline of this request was already extended once.");
        }

        ExtendedUntil = DeadlineAt.AddDays(days);
        ExtensionReason = CatalogText.Required(reason, NoteMaxLength, nameof(reason));
    }

    /// <summary>
    /// Completes a request in progress.
    /// </summary>
    /// <param name="responseSummary">The written response.</param>
    /// <param name="now">The current time (UTC).</param>
    /// <exception cref="PrivacyWorkflowException">The request is not in progress.</exception>
    public void Complete(string? responseSummary, DateTime now)
    {
        Require(PrivacyRequestStatuses.InProgress);
        CompletedAt = now;
        ResponseSummary = CatalogText.Optional(responseSummary, ResponseMaxLength, nameof(responseSummary));
        Status = PrivacyRequestStatuses.Completed;
    }

    /// <summary>
    /// Stores the outcome of an executed erasure and closes the request.
    /// </summary>
    /// <param name="legalHolds">The legal holds (a JSON array, empty when none).</param>
    /// <param name="erasureSummary">The summary of what was erased and kept.</param>
    /// <param name="actor">The executing user.</param>
    /// <param name="now">The current time (UTC).</param>
    /// <exception cref="PrivacyWorkflowException">The request is closed or is not an erasure.</exception>
    public void RecordErasure(JsonElement legalHolds, JsonElement erasureSummary, Guid? actor, DateTime now)
    {
        EnsureErasureAllowed();
        var held = legalHolds.ValueKind == JsonValueKind.Array && legalHolds.GetArrayLength() > 0;
        Status = held ? PrivacyRequestStatuses.PartiallyCompletedLegalHold : PrivacyRequestStatuses.Completed;
        LegalHolds = legalHolds;
        ErasureSummary = erasureSummary;
        HandledBy = actor;
        CompletedAt = now;
    }

    /// <summary>
    /// Checks that the request is an open erasure request.
    /// </summary>
    /// <exception cref="PrivacyWorkflowException">The request is closed or is not an erasure.</exception>
    public void EnsureErasureAllowed()
    {
        if (IsClosed)
        {
            throw new PrivacyWorkflowException("The request is already closed.");
        }

        if (!string.Equals(RequestType, PrivacyRequestTypes.Erasure, StringComparison.Ordinal))
        {
            throw new PrivacyWorkflowException("Only erasure requests are executed here: other request types go through the workflow (verify-identity, start, complete).");
        }
    }

    /// <summary>
    /// Sets the written response of a request closed by an erasure.
    /// </summary>
    /// <param name="responseSummary">The response.</param>
    public void SetResponse(string? responseSummary) =>
        ResponseSummary = CatalogText.Optional(responseSummary, ResponseMaxLength, nameof(responseSummary));

    private void Require(params string[] allowed)
    {
        if (!allowed.Contains(Status, StringComparer.Ordinal))
        {
            throw new PrivacyWorkflowException($"Request is {Status}: expected {string.Join(" or ", allowed)}.");
        }
    }
}
