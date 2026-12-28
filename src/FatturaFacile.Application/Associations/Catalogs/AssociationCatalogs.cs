// <copyright file="AssociationCatalogs.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;

namespace FatturaFacile.Application.Associations.Catalogs;

/// <summary>The catalogs of the module by the name used in the route.</summary>
public static class AssociationCatalogs
{
    /// <summary>Gets every catalog.</summary>
    public static IReadOnlyDictionary<string, ICatalogDefinition> All { get; } = RegistryCatalogs.All
        .Concat(OperationCatalogs.All)
        .Concat(FinanceCatalogs.All)
        .ToDictionary(c => c.Name, StringComparer.Ordinal);

    /// <summary>Finds a catalog.</summary>
    /// <param name="name">The name.</param>
    /// <returns>The catalog.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The catalog is unknown.</exception>
    public static ICatalogDefinition Get(string name) =>
        All.TryGetValue(name, out var found) ? found : throw AssociationErrors.NotFound("Unknown catalog.");
}
