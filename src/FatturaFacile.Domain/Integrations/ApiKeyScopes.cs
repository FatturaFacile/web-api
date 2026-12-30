// <copyright file="ApiKeyScopes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Enums;

namespace FatturaFacile.Domain.Integrations;

/// <summary>
/// The scopes of an API key. "module.access" scopes apply to module routes, "resource:access" scopes to the public
/// API; each one is bounded by an access on one module, so that a key never does more than its creator.
/// </summary>
public static class ApiKeyScopes
{
    /// <summary>The reporting feed.</summary>
    public const string ReportingRead = "reporting.read";

    /// <summary>Read sales documents.</summary>
    public const string InvoicesRead = "invoices:read";

    /// <summary>Create draft sales documents (also reads them).</summary>
    public const string InvoicesWrite = "invoices:write";

    /// <summary>Read customers.</summary>
    public const string ClientsRead = "clients:read";

    /// <summary>Read F24 deadlines.</summary>
    public const string F24Read = "f24:read";

    /// <summary>Read message templates.</summary>
    public const string TemplatesRead = "templates:read";

    /// <summary>Gets every scope a key can be given.</summary>
    public static IReadOnlyList<string> All { get; } = [ReportingRead, InvoicesRead, InvoicesWrite, ClientsRead, F24Read, TemplatesRead];

    /// <summary>Gets the module access that bounds a scope.</summary>
    /// <param name="scope">The scope.</param>
    /// <returns>The module and access, or null for an unknown scope.</returns>
    public static (string Module, ModuleAccessLevel Access)? Resolve(string? scope) => scope switch
    {
        ReportingRead => ("reporting", ModuleAccessLevel.Read),
        InvoicesRead => ("invoicing", ModuleAccessLevel.Read),
        InvoicesWrite => ("invoicing", ModuleAccessLevel.Write),
        ClientsRead => ("crm", ModuleAccessLevel.Read),
        F24Read => ("treasury", ModuleAccessLevel.Read),
        TemplatesRead => ("communication", ModuleAccessLevel.Read),
        _ => null,
    };

    /// <summary>Determines whether the granted scopes cover a required one; ":write" also reads.</summary>
    /// <param name="granted">The scopes of the key.</param>
    /// <param name="required">The required scope.</param>
    /// <returns><see langword="true"/> when covered.</returns>
    public static bool Grants(IReadOnlyCollection<string> granted, string required)
    {
        ArgumentNullException.ThrowIfNull(granted);
        ArgumentNullException.ThrowIfNull(required);
        return granted.Contains(required, StringComparer.Ordinal)
            || (required.EndsWith(":read", StringComparison.Ordinal) && granted.Contains(required[..^":read".Length] + ":write", StringComparer.Ordinal));
    }
}
