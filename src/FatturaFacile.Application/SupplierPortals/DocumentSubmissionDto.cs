// <copyright file="DocumentSubmissionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A submitted document.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="RequirementId">The requirement.</param>
/// <param name="RequirementCode">The requirement code.</param>
/// <param name="RequirementName">The requirement name.</param>
/// <param name="Status">The status.</param>
/// <param name="Reference">The reference.</param>
/// <param name="IssuedAt">Issue date.</param>
/// <param name="ExpiresAt">Expiry date.</param>
/// <param name="IsExpired">Whether expired.</param>
/// <param name="HasFile">Whether a file is stored.</param>
/// <param name="OriginalName">The file name.</param>
/// <param name="MimeType">The media type.</param>
/// <param name="FileSize">The size.</param>
/// <param name="SubmittedVia">buyer or portal.</param>
/// <param name="ReviewedAt">Review time.</param>
/// <param name="RejectionReason">Rejection reason.</param>
/// <param name="CreatedAt">Creation time.</param>
public sealed record DocumentSubmissionDto(Guid Id, Guid SupplierId, Guid RequirementId, string? RequirementCode, string? RequirementName, string Status, string? Reference, DateOnly? IssuedAt, DateOnly? ExpiresAt, bool IsExpired, bool HasFile, string? OriginalName, string? MimeType, long? FileSize, string SubmittedVia, DateTime? ReviewedAt, string? RejectionReason, DateTime? CreatedAt)
{
    /// <summary>Gets the supplier name, on the buyer side.</summary>
    public string? SupplierName { get; init; }

    /// <summary>Gets the onboarding of the supplier, on the buyer side.</summary>
    public Guid? OnboardingId { get; init; }

    /// <summary>Gets a value indicating whether the document is mandatory.</summary>
    public bool? IsMandatory { get; init; }

    /// <summary>Gets the days left before expiry.</summary>
    public int? DaysToExpiry { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the status, under the name the supplier area reads.</summary>
    public string VerificationStatus => Status switch
    {
        SupplierPortalVocabulary.Submitted => "PENDING_REVIEW",
        SupplierPortalVocabulary.Accepted => IsExpired ? "EXPIRED" : "APPROVED",
        SupplierPortalVocabulary.Rejected => "REJECTED",
        "expired" => "EXPIRED",
        _ => "SUPERSEDED",
    };

    /// <summary>Gets what the reviewer noted; only the buyer sees it.</summary>
    public string? ReviewerNotes { get; init; }

    /// <summary>Gets the criticality of the requirement.</summary>
    public string? Criticality { get; init; }
}
