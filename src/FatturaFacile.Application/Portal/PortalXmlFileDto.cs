// <copyright file="PortalXmlFileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Portal;

/// <summary>
/// Binary XML payload returned by customer portal FatturaPA XML download endpoints.
/// </summary>
/// <param name="Content">The UTF-8 XML bytes.</param>
/// <param name="ContentType">The MIME content type (application/xml).</param>
/// <param name="FileName">The sanitized download file name.</param>
public sealed record PortalXmlFileDto(
    ReadOnlyMemory<byte> Content,
    string ContentType,
    string FileName);
