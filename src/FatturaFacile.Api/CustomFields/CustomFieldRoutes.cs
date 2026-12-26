// <copyright file="CustomFieldRoutes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.CustomFields;

/// <summary>The route and module of the custom fields.</summary>
public static class CustomFieldRoutes
{
    /// <summary>The root route.</summary>
    public const string Root = "api/v{version:apiVersion}/custom-fields";

    /// <summary>The module.</summary>
    public const string Module = "custom_fields";
}
