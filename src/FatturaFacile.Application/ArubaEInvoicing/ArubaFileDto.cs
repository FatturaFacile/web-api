// <copyright file="ArubaFileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>A file served by the Aruba module.</summary>
/// <param name="Content">The bytes.</param>
/// <param name="FileName">The name of the file.</param>
/// <param name="ContentType">The media type.</param>
public sealed record ArubaFileDto(ReadOnlyMemory<byte> Content, string FileName, string ContentType);
