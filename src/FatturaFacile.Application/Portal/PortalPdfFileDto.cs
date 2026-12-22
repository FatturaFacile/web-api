// <copyright file="PortalPdfFileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Portal;

/// <summary>
/// Rendered PDF file payload for portal document downloads.
/// </summary>
/// <param name="Content">The PDF bytes.</param>
/// <param name="ContentType">The MIME content type.</param>
/// <param name="FileName">The suggested file name.</param>
public sealed record PortalPdfFileDto(ReadOnlyMemory<byte> Content, string ContentType, string FileName);
