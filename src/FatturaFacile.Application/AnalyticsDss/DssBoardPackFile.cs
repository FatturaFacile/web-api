// <copyright file="DssBoardPackFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>A rendered board pack.</summary>
/// <param name="FileName">The file name.</param>
/// <param name="MimeType">The media type.</param>
/// <param name="Content">The bytes.</param>
public sealed record DssBoardPackFile(string FileName, string MimeType, ReadOnlyMemory<byte> Content);
