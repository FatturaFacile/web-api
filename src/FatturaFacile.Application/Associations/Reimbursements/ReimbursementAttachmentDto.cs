// <copyright file="ReimbursementAttachmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Reimbursements;

/// <summary>A proof of a reimbursement; its storage path is never exposed.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="ReimbursementId">The reimbursement.</param>
/// <param name="OriginalName">The name of the file.</param>
/// <param name="MimeType">The content type.</param>
/// <param name="Size">The size in bytes.</param>
public sealed record ReimbursementAttachmentDto(Guid Id, Guid ReimbursementId, string OriginalName, string? MimeType, long Size);
