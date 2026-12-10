// <copyright file="CpqDocumentFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Documents;

/// <summary>
/// A stored PDF of a quote.
/// </summary>
/// <param name="Content">The bytes.</param>
/// <param name="FileName">The download name.</param>
/// <param name="ContentType">The media type.</param>
public sealed record CpqDocumentFile(ReadOnlyMemory<byte> Content, string FileName, string ContentType);
