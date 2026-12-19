// <copyright file="DmsFileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>The plain content of a file of the vault.</summary>
/// <param name="Content">The content.</param>
/// <param name="ContentType">The content type.</param>
/// <param name="FileName">The name of the uploaded file.</param>
public sealed record DmsFileDto(ReadOnlyMemory<byte> Content, string ContentType, string FileName);
