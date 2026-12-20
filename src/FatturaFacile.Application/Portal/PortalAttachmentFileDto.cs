// <copyright file="PortalAttachmentFileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Portal;

/// <summary>
/// Downloaded portal attachment payload.
/// </summary>
/// <param name="Content">The file bytes.</param>
/// <param name="ContentType">The MIME content type.</param>
/// <param name="FileName">The original file name.</param>
public sealed record PortalAttachmentFileDto(ReadOnlyMemory<byte> Content, string ContentType, string FileName);
