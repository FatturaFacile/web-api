// <copyright file="RemittanceFileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>A downloadable file of a remittance.</summary>
/// <param name="FileName">The file name.</param>
/// <param name="ContentType">The media type.</param>
/// <param name="Content">The content.</param>
public sealed record RemittanceFileDto(string FileName, string ContentType, ReadOnlyMemory<byte> Content);
