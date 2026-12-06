// <copyright file="DsarRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// A data subject access request with its statutory deadline (GDPR art. 12 and 15 to 21, nLPD art. 25 and 28; table
/// "privacy_dsar_requests").
/// </summary>
public sealed class DsarRequest : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The days the request has to be answered within.
    /// </summary>
    public const int DeadlineDays = 30;

    /// <summary>
    /// The maximum days a deadline can be extended by.
    /// </summary>
    public const int MaxExtensionDays = 60;

    /// <summary>
    /// The package status of a package that is being built.
    /// </summary>
    public const string PackageProcessing = "processing";

    /// <summary>
    /// The package status of a package that can be downloaded.
    /// </summary>
    public const string PackageReady = "ready";

    /// <summary>
    /// The package status of a package whose build failed.
    /// </summary>
    public const string PackageFailed = "failed";

    /// <summary>
    /// Initializes a new instance of the <see cref="DsarRequest"/> class in the "open" state.
    /// </summary>
    /// <param name="requestNumber">The request number ("DSAR-2026-0001").</param>
    /// <param name="subjectType">The kind of data subject, a <see cref="DsarSubjectTypes"/> value.</param>
    /// <param name="subjectEmail">The e-mail of the data subject.</param>
    /// <param name="subjectFullName">The full name of the data subject.</param>
    /// <param name="requestType">The kind of request, a <see cref="DsarRequestTypes"/> value.</param>
    /// <param name="receivedAt">The instant the request was received (UTC).</param>
    public DsarRequest(string requestNumber, string subjectType, string subjectEmail, string subjectFullName, string requestType, DateTime receivedAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(requestNumber);
        ArgumentException.ThrowIfNullOrWhiteSpace(subjectEmail);
        ArgumentException.ThrowIfNullOrWhiteSpace(subjectFullName);
        if (!DsarSubjectTypes.IsValid(subjectType))
        {
            throw new ArgumentException("Unknown subject type '" + subjectType + "'.", nameof(subjectType));
        }

        if (!DsarRequestTypes.IsValid(requestType))
        {
            throw new ArgumentException("Unknown request type '" + requestType + "'.", nameof(requestType));
        }

        RequestNumber = requestNumber;
        SubjectType = subjectType;
        SubjectEmail = subjectEmail.Trim();
        SubjectFullName = subjectFullName.Trim();
        RequestType = requestType;
        ReceivedAt = receivedAt;
        StatutoryDeadlineAt = receivedAt.AddDays(DeadlineDays);
        Status = DsarStatuses.Open;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the request number, unique within the tenant.
    /// </summary>
    public string RequestNumber { get; }

    /// <summary>
    /// Gets the kind of data subject, a <see cref="DsarSubjectTypes"/> value.
    /// </summary>
    public string SubjectType { get; }

    /// <summary>
    /// Gets the identifier of the record of the data subject (a contact, an employee), when linked.
    /// </summary>
    public string? SubjectEntityId { get; private set; }

    /// <summary>
    /// Gets the e-mail of the data subject.
    /// </summary>
    public string SubjectEmail { get; }

    /// <summary>
    /// Gets the full name of the data subject.
    /// </summary>
    public string SubjectFullName { get; }

    /// <summary>
    /// Gets the kind of request, a <see cref="DsarRequestTypes"/> value.
    /// </summary>
    public string RequestType { get; }

    /// <summary>
    /// Gets the instant the request was received.
    /// </summary>
    public DateTime ReceivedAt { get; }

    /// <summary>
    /// Gets the instant the request has to be answered by.
    /// </summary>
    public DateTime StatutoryDeadlineAt { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the deadline was extended.
    /// </summary>
    public bool DeadlineExtended { get; private set; }

    /// <summary>
    /// Gets the justification of the extension.
    /// </summary>
    public string? ExtensionJustification { get; private set; }

    /// <summary>
    /// Gets the lifecycle state, a <see cref="DsarStatuses"/> value.
    /// </summary>
    public string Status { get; private set; }

    /// <summary>
    /// Gets the instant the identity of the requester was verified.
    /// </summary>
    public DateTime? IdentityVerifiedAt { get; private set; }

    /// <summary>
    /// Gets the method the identity was verified with.
    /// </summary>
    public string? IdentityVerificationMethod { get; private set; }

    /// <summary>
    /// Gets the instant the request was completed.
    /// </summary>
    public DateTime? CompletedAt { get; private set; }

    /// <summary>
    /// Gets the legal justification of a partial refusal (a fiscal retention duty).
    /// </summary>
    public string? RefusalLegalJustification { get; private set; }

    /// <summary>
    /// Gets the storage path of the portable data package.
    /// </summary>
    public string? ExportArtifactPath { get; private set; }

    /// <summary>
    /// Gets the state of the portable data package.
    /// </summary>
    public string? PackageStatus { get; private set; }

    /// <summary>
    /// Gets the audit notes.
    /// </summary>
    public string? AuditNotes { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the request is closed.
    /// </summary>
    public bool IsClosed => DsarStatuses.IsClosed(Status);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Links the request to the record of the data subject.
    /// </summary>
    /// <param name="entityId">The record identifier, or <see langword="null"/>.</param>
    public void LinkSubject(string? entityId) => SubjectEntityId = string.IsNullOrWhiteSpace(entityId) ? null : entityId.Trim();

    /// <summary>
    /// Sets the audit notes.
    /// </summary>
    /// <param name="notes">The notes, or <see langword="null"/>.</param>
    public void SetAuditNotes(string? notes) => AuditNotes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();

    /// <summary>
    /// Records the identity check of the requester; only an open request can be verified.
    /// </summary>
    /// <param name="method">The verification method.</param>
    /// <param name="at">The instant of the check (UTC).</param>
    /// <exception cref="BusinessRuleViolationException">The request is not open.</exception>
    public void VerifyIdentity(string method, DateTime at)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(method);
        if (!string.Equals(Status, DsarStatuses.Open, StringComparison.Ordinal))
        {
            throw new BusinessRuleViolationException("dsar_not_open", "Only an open request can have its identity verified.");
        }

        Status = DsarStatuses.IdentityVerified;
        IdentityVerifiedAt = at;
        IdentityVerificationMethod = method.Trim();
    }

    /// <summary>
    /// Extends the deadline once (GDPR art. 12(3)); the days are capped at <see cref="MaxExtensionDays"/>.
    /// </summary>
    /// <param name="days">The days to add.</param>
    /// <param name="justification">The justification.</param>
    /// <exception cref="BusinessRuleViolationException">The request is closed or was already extended.</exception>
    public void Extend(int days, string justification)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(justification);
        if (IsClosed || DeadlineExtended)
        {
            throw new BusinessRuleViolationException("dsar_not_extendable", "A closed or already extended request cannot be extended.");
        }

        DeadlineExtended = true;
        ExtensionJustification = justification.Trim();
        StatutoryDeadlineAt = StatutoryDeadlineAt.AddDays(Math.Min(days, MaxExtensionDays));
    }

    /// <summary>
    /// Closes the request after an erasure.
    /// </summary>
    /// <param name="partiallyRefused">Whether data under a fiscal retention duty were kept.</param>
    /// <param name="at">The instant (UTC).</param>
    /// <param name="refusalJustification">The legal justification of the partial refusal.</param>
    public void CompleteErasure(bool partiallyRefused, DateTime at, string? refusalJustification)
    {
        Status = partiallyRefused ? DsarStatuses.PartiallyRefusedFiscalRetention : DsarStatuses.Completed;
        CompletedAt = at;
        RefusalLegalJustification = refusalJustification;
    }

    /// <summary>
    /// Records the state of the portable data package.
    /// </summary>
    /// <param name="status">A package status.</param>
    /// <param name="artifactPath">The storage path of the package, when ready.</param>
    public void SetPackage(string status, string? artifactPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(status);
        PackageStatus = status;
        if (artifactPath is not null)
        {
            ExportArtifactPath = artifactPath;
        }
    }

    /// <summary>
    /// Gets the whole days left before the deadline, or <see langword="null"/> for a closed request.
    /// </summary>
    /// <param name="now">The current instant (UTC).</param>
    /// <returns>The days, negative when overdue.</returns>
    public int? DaysRemaining(DateTime now) => IsClosed ? null : (int)Math.Floor((StatutoryDeadlineAt - now).TotalDays);

    /// <summary>
    /// Determines whether the deadline passed while the request is open.
    /// </summary>
    /// <param name="now">The current instant (UTC).</param>
    /// <returns><see langword="true"/> when overdue.</returns>
    public bool IsOverdue(DateTime now) => !IsClosed && StatutoryDeadlineAt < now;
}
