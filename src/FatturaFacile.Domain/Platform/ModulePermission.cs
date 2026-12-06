// <copyright file="ModulePermission.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Platform;

/// <summary>
/// Who may read or write a module (table "module_permissions", seeded from Laravel "config/permissions.php"): the
/// roles allowed by default and the extra permission names that open the access.
/// </summary>
public sealed class ModulePermission : BaseEnterpriseEntity
{
    private readonly List<string> _allowedRoles = [];
    private readonly List<string> _grants = [];

    /// <summary>
    /// Initializes a new instance of the <see cref="ModulePermission"/> class.
    /// </summary>
    /// <param name="module">The module key, for example "crm".</param>
    /// <param name="access">The access level.</param>
    /// <param name="allowedRoles">The roles allowed; "*" means every member.</param>
    /// <param name="grants">The extra permission names that open the access, beyond "&lt;module&gt;.&lt;access&gt;" and "*".</param>
    public ModulePermission(string module, ModuleAccessLevel access, IEnumerable<string> allowedRoles, IEnumerable<string>? grants = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(module);
        ArgumentNullException.ThrowIfNull(allowedRoles);
        Module = module.Trim().ToLowerInvariant();
        Access = access;
        Replace(allowedRoles, grants ?? []);
    }

    private ModulePermission()
    {
        Module = string.Empty;
    }

    /// <summary>
    /// Gets the module key.
    /// </summary>
    public string Module { get; }

    /// <summary>
    /// Gets the access level.
    /// </summary>
    public ModuleAccessLevel Access { get; }

    /// <summary>
    /// Gets the roles allowed by default; "*" means every member.
    /// </summary>
    public IReadOnlyList<string> AllowedRoles => _allowedRoles.AsReadOnly();

    /// <summary>
    /// Gets the extra permission names that open the access.
    /// </summary>
    public IReadOnlyList<string> Grants => _grants.AsReadOnly();

    /// <summary>
    /// Replaces the allowed roles and the extra grants.
    /// </summary>
    /// <param name="allowedRoles">The roles allowed.</param>
    /// <param name="grants">The extra permission names.</param>
    public void Replace(IEnumerable<string> allowedRoles, IEnumerable<string> grants)
    {
        ArgumentNullException.ThrowIfNull(allowedRoles);
        ArgumentNullException.ThrowIfNull(grants);
        _allowedRoles.Clear();
        _allowedRoles.AddRange(allowedRoles.Where(r => !string.IsNullOrWhiteSpace(r)).Select(r => r.Trim()).Distinct(StringComparer.Ordinal));
        _grants.Clear();
        _grants.AddRange(grants.Where(g => !string.IsNullOrWhiteSpace(g)).Select(g => g.Trim()).Distinct(StringComparer.Ordinal));
    }
}
