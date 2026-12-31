// <copyright file="PermissionCatalogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>The permission keys grouped by module and resource.</summary>
/// <param name="Catalog">The actions of each resource of each module.</param>
public sealed record PermissionCatalogDto(IReadOnlyDictionary<string, IReadOnlyDictionary<string, IReadOnlyList<string>>> Catalog);
