// <copyright file="OriginDocumentFileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>A proof to download.</summary>
/// <param name="Content">The content.</param>
/// <param name="ContentType">The content type.</param>
/// <param name="FileName">The file name.</param>
public sealed record OriginDocumentFileDto(ReadOnlyMemory<byte> Content, string ContentType, string FileName);
