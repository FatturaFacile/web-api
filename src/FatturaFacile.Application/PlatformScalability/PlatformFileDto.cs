// <copyright file="PlatformFileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>A stored file.</summary>
/// <param name="FileName">The download name.</param>
/// <param name="ContentType">The content type.</param>
/// <param name="Content">The content.</param>
public sealed record PlatformFileDto(string FileName, string ContentType, ReadOnlyMemory<byte> Content);
