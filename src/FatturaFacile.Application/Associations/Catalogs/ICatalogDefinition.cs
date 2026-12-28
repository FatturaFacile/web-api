// <copyright file="ICatalogDefinition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Catalogs;

/// <summary>The description of one catalog.</summary>
public interface ICatalogDefinition
{
    /// <summary>Gets the name of the catalog in the route.</summary>
    public string Name { get; }

    /// <summary>Gets a value indicating whether reading and writing need the data protection capability.</summary>
    public bool IsPrivacy { get; }

    /// <summary>Binds the catalog to the repositories of the request.</summary>
    /// <param name="services">The services of the request.</param>
    /// <returns>The catalog.</returns>
    public IAssociationCatalog Bind(IServiceProvider services);
}
