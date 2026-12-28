// <copyright file="ArtifactContentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The download of a document.</summary>
/// <param name="Content">The bytes.</param>
/// <param name="MimeType">The media type.</param>
/// <param name="FileName">The download name.</param>
public sealed record ArtifactContentDto(ReadOnlyMemory<byte> Content, string MimeType, string FileName);
