// <copyright file="AcademySandbox.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.Academy.Missions;

/// <summary>
/// Tells whether a tenant is a Demo / Sandbox tenant: the flag "sandbox" of its settings is the JSON value true.
/// </summary>
public static class AcademySandbox
{
    /// <summary>The settings key.</summary>
    public const string SettingsKey = "sandbox";

    /// <summary>Tells whether the tenant is a sandbox.</summary>
    /// <param name="tenant">The tenant.</param>
    /// <returns><see langword="true"/> for a sandbox tenant.</returns>
    public static bool IsSandbox(Tenant tenant)
    {
        ArgumentNullException.ThrowIfNull(tenant);
        return tenant.Settings is { } settings && settings.TryGetValue(SettingsKey, out var value) && value.ValueKind == JsonValueKind.True;
    }
}
