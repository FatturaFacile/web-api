// <copyright file="DocumentFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>An uploaded file.</summary>
/// <param name="FileName">The client file name.</param>
/// <param name="ContentType">The client MIME type.</param>
/// <param name="Content">The content.</param>
public sealed record DocumentFile(string FileName, string? ContentType, ReadOnlyMemory<byte> Content);
