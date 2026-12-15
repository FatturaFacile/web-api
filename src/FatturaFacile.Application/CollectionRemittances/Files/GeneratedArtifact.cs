// <copyright file="GeneratedArtifact.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollectionRemittances.Files;

/// <summary>A generated file of a remittance.</summary>
/// <param name="Kind">The kind (main, assifact, fatturapa_cession, cession_bordereau).</param>
/// <param name="FileName">The file name.</param>
/// <param name="Content">The text content.</param>
public sealed record GeneratedArtifact(string Kind, string FileName, string Content);
