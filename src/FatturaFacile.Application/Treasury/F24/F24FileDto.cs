// <copyright file="F24FileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>A file to download.</summary>
/// <param name="Content">The bytes.</param>
/// <param name="FileName">The name.</param>
/// <param name="Hash">The SHA-256, if stored.</param>
public sealed record F24FileDto(
    ReadOnlyMemory<byte> Content,
    string FileName,
    string? Hash);
