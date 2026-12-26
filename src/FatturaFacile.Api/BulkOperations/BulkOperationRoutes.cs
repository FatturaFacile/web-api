// <copyright file="BulkOperationRoutes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.BulkOperations;

/// <summary>The shared values of the bulk operation routes.</summary>
public static class BulkOperationRoutes
{
    /// <summary>The route prefix.</summary>
    public const string Root = "api/v{version:apiVersion}/bulk-operations";

    /// <summary>The module code.</summary>
    public const string Module = "bulk_operations";
}
