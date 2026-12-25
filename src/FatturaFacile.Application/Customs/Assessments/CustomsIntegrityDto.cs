// <copyright file="CustomsIntegrityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>Whether the archived files still match their hashes.</summary>
/// <param name="IsIntact">Whether every file matches.</param>
/// <param name="Files">The outcome by file: "xml", "pdf" and "envelope".</param>
public sealed record CustomsIntegrityDto(bool IsIntact, IReadOnlyDictionary<string, bool> Files);
