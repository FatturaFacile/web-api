// <copyright file="PreservationExportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>The archive of a closed package.</summary>
/// <param name="Content">The bytes of the ZIP archive.</param>
/// <param name="ContentType">The media type.</param>
/// <param name="FileName">The file name.</param>
public sealed record PreservationExportDto(ReadOnlyMemory<byte> Content, string ContentType, string FileName);
