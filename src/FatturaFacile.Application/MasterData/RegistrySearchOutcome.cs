// <copyright file="RegistrySearchOutcome.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterData;

/// <summary>What the registries answered.</summary>
/// <param name="Results">The companies.</param>
/// <param name="Warnings">The registries that did not answer.</param>
public sealed record RegistrySearchOutcome(IReadOnlyList<RegistryResultDto> Results, IReadOnlyList<RegistryWarningDto> Warnings);
