// <copyright file="DataExportRoutes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.DataExport;

/// <summary>The shared values of the data export routes.</summary>
public static class DataExportRoutes
{
    /// <summary>The route prefix.</summary>
    public const string Root = "api/v{version:apiVersion}/exports";

    /// <summary>The module code.</summary>
    public const string Module = "exports";
}
