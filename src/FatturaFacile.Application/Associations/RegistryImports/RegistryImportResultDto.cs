// <copyright file="RegistryImportResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.RegistryImports;

/// <summary>What the confirmation did.</summary>
/// <param name="Created">The people registered.</param>
/// <param name="Updated">The people updated.</param>
/// <param name="Skipped">The rows left out.</param>
public sealed record RegistryImportResultDto(int Created, int Updated, int Skipped);
