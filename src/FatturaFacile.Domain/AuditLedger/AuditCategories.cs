// <copyright file="AuditCategories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AuditLedger;

/// <summary>
/// The categories of the entries of the audit ledger (Laravel "AuditCategory"), with the inference used for the entries that were
/// written without one.
/// </summary>
public static class AuditCategories
{
    /// <summary>A record was created, updated, deleted or restored.</summary>
    public const string Crud = "crud";

    /// <summary>A business operation (the default).</summary>
    public const string Business = "business";

    /// <summary>A security event (sign-in, sign-out, identity).</summary>
    public const string Security = "security";

    /// <summary>A read of sensitive data, an export or a download.</summary>
    public const string Access = "access";

    /// <summary>A platform operation (tenant, backup, the ledger itself).</summary>
    public const string Platform = "platform";

    private static readonly string[] All = [Crud, Business, Security, Access, Platform];

    private static readonly string[] AccessActions = ["VIEWED", "EXPORTED", "DOWNLOADED", "PRINTED", "SENSITIVE_VIEWED"];

    private static readonly string[] SecurityModules = ["AUTH", "ACCESS", "IDENTITY"];

    private static readonly string[] PlatformModules = ["SYSTEM", "PLATFORM", "AUDIT"];

    private static readonly string[] CrudActions = ["CREATED", "UPDATED", "DELETED", "RESTORED"];

    /// <summary>
    /// Gets the known categories.
    /// </summary>
    /// <returns>The categories.</returns>
    public static IReadOnlyList<string> Known() => All;

    /// <summary>
    /// Determines whether a text is a known category.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <returns><see langword="true"/> when it is a category.</returns>
    public static bool IsKnown(string? value) => value is not null && Array.Exists(All, c => string.Equals(c, value, StringComparison.Ordinal));

    /// <summary>
    /// Infers the category of an entry that has none stored.
    /// </summary>
    /// <param name="action">The action.</param>
    /// <param name="moduleCode">The module code.</param>
    /// <returns>The category.</returns>
    public static string Infer(string? action, string? moduleCode)
    {
        var verb = (action ?? string.Empty).ToUpperInvariant();
        var module = (moduleCode ?? string.Empty).ToUpperInvariant();
        var isSecurityModule = In(SecurityModules, module) || module.Contains("SECURITY", StringComparison.Ordinal);
        var isSecurityVerb = verb.StartsWith("LOGIN", StringComparison.Ordinal) || verb.StartsWith("LOGOUT", StringComparison.Ordinal) || verb.Contains("SECURITY", StringComparison.Ordinal);
        if (isSecurityModule || isSecurityVerb)
        {
            return Security;
        }

        if (In(AccessActions, verb) || verb.EndsWith("_VIEWED", StringComparison.Ordinal) || verb.EndsWith("_EXPORTED", StringComparison.Ordinal) || verb.EndsWith("_DOWNLOADED", StringComparison.Ordinal))
        {
            return Access;
        }

        var isPlatform = In(PlatformModules, module) || verb.StartsWith("TENANT_", StringComparison.Ordinal) || verb.StartsWith("AUDIT_", StringComparison.Ordinal) || verb.StartsWith("BACKUP", StringComparison.Ordinal);
        return isPlatform ? Platform : CrudOrBusiness(verb);
    }

    private static string CrudOrBusiness(string verb) => In(CrudActions, verb) ? Crud : Business;

    private static bool In(string[] set, string value) => Array.Exists(set, item => string.Equals(item, value, StringComparison.Ordinal));
}
