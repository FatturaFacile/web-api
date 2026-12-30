// <copyright file="LetterPdf.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Communication;

/// <summary>A rendered letter.</summary>
/// <param name="Content">The PDF.</param>
/// <param name="FileName">The file name.</param>
[SuppressMessage("Performance", "CA1819:Properties should not return arrays", Justification = "The bytes of a file answer.")]
public sealed record LetterPdf(byte[] Content, string FileName);
