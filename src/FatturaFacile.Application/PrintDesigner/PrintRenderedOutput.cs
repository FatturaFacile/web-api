// <copyright file="PrintRenderedOutput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>The bytes produced by a format renderer.</summary>
/// <param name="Content">The content.</param>
/// <param name="PageCount">The number of pages.</param>
public sealed record PrintRenderedOutput(ReadOnlyMemory<byte> Content, int PageCount);
