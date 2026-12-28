// <copyright file="ApiKeyStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Integrations;

/// <summary>The statuses of an API key in the grid.</summary>
public static class ApiKeyStatuses
{
    /// <summary>Not revoked.</summary>
    public const string Active = "active";

    /// <summary>Revoked.</summary>
    public const string Revoked = "revoked";
}
