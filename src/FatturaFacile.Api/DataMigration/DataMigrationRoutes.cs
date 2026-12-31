// <copyright file="DataMigrationRoutes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.DataMigration;

/// <summary>The shared values of the data migration routes.</summary>
public static class DataMigrationRoutes
{
    /// <summary>The route prefix.</summary>
    public const string Root = "api/v{version:apiVersion}/data-migration";

    /// <summary>The module code.</summary>
    public const string Module = "data_migration";
}
