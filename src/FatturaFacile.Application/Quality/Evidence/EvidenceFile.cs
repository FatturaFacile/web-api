// <copyright file="EvidenceFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Evidence;

/// <summary>An uploaded evidence file.</summary>
/// <param name="FileName">The name sent by the client.</param>
/// <param name="Content">The content.</param>
public sealed record EvidenceFile(string FileName, ReadOnlyMemory<byte> Content);
