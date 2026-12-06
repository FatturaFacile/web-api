// <copyright file="RfqAttachmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// An RFQ attachment as the API shows it (Laravel "RfqAttachmentResource").
/// </summary>
/// <param name="Id">The attachment identifier.</param>
/// <param name="RfqId">The RFQ.</param>
/// <param name="FileName">The file name.</param>
/// <param name="MimeType">The MIME type.</param>
/// <param name="FileSizeBytes">The size in bytes.</param>
/// <param name="Sha256Hash">The SHA-256 of the content.</param>
/// <param name="IsVisibleToSuppliers">Whether invited suppliers can download it.</param>
/// <param name="CreatedAt">The upload instant.</param>
public sealed record RfqAttachmentDto(Guid Id, Guid RfqId, string FileName, string MimeType, long FileSizeBytes, string Sha256Hash, bool IsVisibleToSuppliers, DateTime? CreatedAt);
