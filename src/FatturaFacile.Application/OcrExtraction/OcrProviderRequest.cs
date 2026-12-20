// <copyright file="OcrProviderRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>A file an engine has to read.</summary>
/// <param name="Content">The plain content.</param>
/// <param name="ContentType">The content type of the file.</param>
/// <param name="FileName">The name of the file.</param>
/// <param name="Settings">The settings of the engine.</param>
public sealed record OcrProviderRequest(ReadOnlyMemory<byte> Content, string ContentType, string FileName, OcrProviderSettings Settings);
