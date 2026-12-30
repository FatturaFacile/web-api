// <copyright file="PackageBundleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The deposit package with its documents, newest first.</summary>
/// <param name="Package">The package.</param>
/// <param name="Artifacts">The documents.</param>
public sealed record PackageBundleDto(StatutoryPackageDto? Package, IReadOnlyList<StatutoryArtifactDto> Artifacts);
