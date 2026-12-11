// <copyright file="WarrantyClaim.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Returns;

/// <summary>
/// A customer claim on a warranty, optionally linked to the return authorisation that brings the goods back. The validity of the
/// warranty on the claim date is frozen on the claim when it is raised (table "returns_warranty_claims"; Laravel "WarrantyClaim").
/// </summary>
/// <param name="warrantyId">The warranty.</param>
/// <param name="claimNumber">The claim number.</param>
/// <param name="claimDate">The day of the claim.</param>
/// <param name="description">What the customer claims.</param>
/// <param name="isValid">Whether the warranty covered the claim date.</param>
/// <param name="validityNote">Why the warranty did not cover the date.</param>
public sealed class WarrantyClaim(Guid warrantyId, string claimNumber, DateOnly claimDate, string description, bool isValid, string? validityNote) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of the claim number.</summary>
    public const int NumberMaxLength = 40;

    /// <summary>The maximum length of the description.</summary>
    public const int DescriptionMaxLength = 4000;

    /// <summary>The maximum length of the notes of the decision.</summary>
    public const int NotesMaxLength = 2000;

    /// <summary>The maximum length of the validity note.</summary>
    public const int ValidityNoteMaxLength = 100;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the claim number ("CLM-2026-0001").</summary>
    public string ClaimNumber { get; } = CatalogText.Required(claimNumber, NumberMaxLength, nameof(claimNumber));

    /// <summary>Gets the warranty.</summary>
    public Guid WarrantyId { get; } = warrantyId;

    /// <summary>Gets the return authorisation that brings the goods back.</summary>
    public Guid? RmaId { get; private set; }

    /// <summary>Gets the day of the claim.</summary>
    public DateOnly ClaimDate { get; } = claimDate;

    /// <summary>Gets what the customer claims.</summary>
    public string Description { get; } = CatalogText.Required(description, DescriptionMaxLength, nameof(description));

    /// <summary>Gets the status (see <see cref="WarrantyClaimStatuses"/>).</summary>
    public string Status { get; private set; } = WarrantyClaimStatuses.Open;

    /// <summary>Gets a value indicating whether the warranty covered the claim date.</summary>
    public bool IsValid { get; } = isValid;

    /// <summary>Gets why the warranty did not cover the date.</summary>
    public string? ValidityNote { get; } = CatalogText.Optional(validityNote, ValidityNoteMaxLength, nameof(validityNote));

    /// <summary>Gets the notes of the decision.</summary>
    public string? DecisionNotes { get; private set; }

    /// <summary>Gets when the claim was accepted or refused.</summary>
    public DateTime? DecidedAt { get; private set; }

    /// <summary>Gets when the claim was settled.</summary>
    public DateTime? ResolvedAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Links the claim to the return authorisation that brings the goods back.
    /// </summary>
    /// <param name="rmaId">The return authorisation.</param>
    public void LinkRma(Guid? rmaId) => RmaId = rmaId;

    /// <summary>
    /// Accepts the claim.
    /// </summary>
    /// <param name="at">When.</param>
    /// <param name="notes">The notes of the decision.</param>
    public void Accept(DateTime at, string? notes)
    {
        Status = WarrantyClaimStatuses.Accepted;
        DecisionNotes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));
        DecidedAt = at;
    }

    /// <summary>
    /// Refuses the claim.
    /// </summary>
    /// <param name="at">When.</param>
    /// <param name="reason">Why.</param>
    public void Reject(DateTime at, string reason)
    {
        Status = WarrantyClaimStatuses.Rejected;
        DecisionNotes = CatalogText.Required(reason, NotesMaxLength, nameof(reason));
        DecidedAt = at;
    }

    /// <summary>
    /// Settles the accepted claim.
    /// </summary>
    /// <param name="at">When.</param>
    public void Resolve(DateTime at)
    {
        Status = WarrantyClaimStatuses.Resolved;
        ResolvedAt = at;
    }
}
