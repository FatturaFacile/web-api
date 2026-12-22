// <copyright file="PortalAttachmentSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Portal;

/// <summary>
/// Summary metadata of an attachment returned inside portal resources.
/// </summary>
/// <param name="Id">The attachment identifier.</param>
/// <param name="OriginalName">The original file name.</param>
/// <param name="MimeType">The MIME content type.</param>
/// <param name="Size">The file size in bytes.</param>
public sealed record PortalAttachmentSummaryDto(
    Guid Id,
    string OriginalName,
    string MimeType,
    long Size);
