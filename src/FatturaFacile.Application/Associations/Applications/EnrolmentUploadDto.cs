// <copyright file="EnrolmentUploadDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Applications;

/// <summary>A document uploaded with an application.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="FormDocumentId">The requested document.</param>
/// <param name="OriginalName">The file name.</param>
/// <param name="MimeType">The content type.</param>
/// <param name="Size">The size in bytes.</param>
public sealed record EnrolmentUploadDto(
    Guid Id,
    Guid FormDocumentId,
    string OriginalName,
    string? MimeType,
    long Size);
