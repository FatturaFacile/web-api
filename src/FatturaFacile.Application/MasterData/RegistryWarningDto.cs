// <copyright file="RegistryWarningDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterData;

/// <summary>A registry that did not answer.</summary>
/// <param name="Registry">"ch", "it" or "eu".</param>
/// <param name="Reason">"unavailable" or "circuit_open".</param>
public sealed record RegistryWarningDto(string Registry, string Reason);
