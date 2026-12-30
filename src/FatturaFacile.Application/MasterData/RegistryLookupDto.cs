// <copyright file="RegistryLookupDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterData;

/// <summary>A registry lookup and how the term was read.</summary>
/// <param name="Results">The companies.</param>
/// <param name="QueryType">The kind of term.</param>
/// <param name="NormalizedTerm">The term searched.</param>
/// <param name="FromCache">Whether the answer was cached.</param>
/// <param name="Warnings">The registries that did not answer.</param>
public sealed record RegistryLookupDto(
    IReadOnlyList<RegistryResultDto> Results,
    string QueryType,
    string NormalizedTerm,
    bool FromCache,
    IReadOnlyList<RegistryWarningDto> Warnings);
