// <copyright file="ChildcareChildDocumentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>A document in the folder of a child.</summary>
/// <param name="Id">The document.</param>
/// <param name="ChildId">The child.</param>
/// <param name="RequirementId">The form it answers.</param>
/// <param name="Title">The title.</param>
/// <param name="Status">requested, returned or signed.</param>
/// <param name="MimeType">The content type of the file.</param>
/// <param name="FileHash">The SHA-256 of the file.</param>
/// <param name="SignedName">The name of the signer.</param>
/// <param name="SignedAt">When it was signed.</param>
/// <param name="SignedByContactId">The family contact who signed.</param>
/// <param name="UploadedBy">The staff member who added it.</param>
/// <param name="CreatedAt">When it was added.</param>
/// <param name="UpdatedAt">When it was changed.</param>
public sealed record ChildcareChildDocumentDto(
    Guid Id,
    Guid ChildId,
    Guid? RequirementId,
    string Title,
    string Status,
    string? MimeType,
    string? FileHash,
    string? SignedName,
    DateTime? SignedAt,
    Guid? SignedByContactId,
    Guid? UploadedBy,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
