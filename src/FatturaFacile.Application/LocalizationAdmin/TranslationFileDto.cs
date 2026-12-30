// <copyright file="TranslationFileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>An exported translation sheet.</summary>
/// <param name="Content">The bytes.</param>
/// <param name="ContentType">The media type.</param>
/// <param name="FileName">The file name.</param>
public sealed record TranslationFileDto(ReadOnlyMemory<byte> Content, string ContentType, string FileName);
