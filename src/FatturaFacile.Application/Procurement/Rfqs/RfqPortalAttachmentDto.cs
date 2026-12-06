// <copyright file="RfqPortalAttachmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// An attachment the suppliers can download from the bidding portal.
/// </summary>
/// <param name="Id">The attachment.</param>
/// <param name="FileName">The file name.</param>
/// <param name="MimeType">The MIME type.</param>
/// <param name="FileSizeBytes">The size in bytes.</param>
public sealed record RfqPortalAttachmentDto(Guid Id, string FileName, string MimeType, long FileSizeBytes);
