// <copyright file="AuthorizationPolicies.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Hosting;

/// <summary>
/// Named authorization policies.
/// </summary>
public static class AuthorizationPolicies
{
    /// <summary>
    /// Requires a platform administrator (Laravel "platform.admin" middleware).
    /// </summary>
    public const string PlatformAdmin = "PlatformAdmin";

    /// <summary>
    /// Guards the API documentation (Laravel "ProtectApiDocumentation" middleware).
    /// </summary>
    public const string ApiDocumentation = "ApiDocumentation";
}
