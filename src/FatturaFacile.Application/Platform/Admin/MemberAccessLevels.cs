// <copyright file="MemberAccessLevels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Translates between the per-module access levels ("blocked", "read", "write") and the granular permission tokens
/// of a membership ("deny:crm", "crm.read", "crm.write", "deny:crm.write").
/// </summary>
public static class MemberAccessLevels
{
    /// <summary>
    /// Reads the module levels that differ from the default out of the permission tokens.
    /// </summary>
    /// <param name="permissions">The permission tokens.</param>
    /// <param name="modules">The module catalogue.</param>
    /// <returns>The level of every module that has one.</returns>
    public static IReadOnlyDictionary<string, string> LevelsOf(IReadOnlyCollection<string> permissions, IEnumerable<string> modules)
    {
        ArgumentNullException.ThrowIfNull(permissions);
        ArgumentNullException.ThrowIfNull(modules);
        Dictionary<string, string> levels = [with(StringComparer.Ordinal)];
        foreach (var module in modules)
        {
            var level = LevelOf(permissions, module);
            if (level is not null)
            {
                levels[module] = level;
            }
        }

        return levels;
    }

    /// <summary>
    /// Applies module levels to the permission tokens: the tokens of the touched modules are replaced.
    /// </summary>
    /// <param name="permissions">The current permission tokens.</param>
    /// <param name="levels">The level to set per module.</param>
    /// <returns>The new permission tokens, without duplicates.</returns>
    public static IReadOnlyList<string> Apply(IEnumerable<string> permissions, IReadOnlyDictionary<string, string?> levels)
    {
        ArgumentNullException.ThrowIfNull(permissions);
        ArgumentNullException.ThrowIfNull(levels);
        var result = permissions.ToList();
        foreach (var (module, level) in levels)
        {
            string[] managed = ["deny:" + module, "deny:" + module + ".write", module + ".read", module + ".write"];
            _ = result.RemoveAll(p => managed.Contains(p, StringComparer.Ordinal));
            result.AddRange(level switch
            {
                AdminAccessCatalog.LevelBlocked => ["deny:" + module],
                AdminAccessCatalog.LevelRead => [module + ".read", "deny:" + module + ".write"],
                AdminAccessCatalog.LevelWrite => [module + ".read", module + ".write"],
                _ => Array.Empty<string>(),
            });
        }

        return [.. result.Distinct(StringComparer.Ordinal)];
    }

    private static string? LevelOf(IReadOnlyCollection<string> permissions, string module)
    {
        if (permissions.Contains("deny:" + module, StringComparer.Ordinal))
        {
            return AdminAccessCatalog.LevelBlocked;
        }

        if (permissions.Contains(module + ".write", StringComparer.Ordinal))
        {
            return AdminAccessCatalog.LevelWrite;
        }

        var readOnly = permissions.Contains("deny:" + module + ".write", StringComparer.Ordinal)
            || permissions.Contains(module + ".read", StringComparer.Ordinal);
        return readOnly ? AdminAccessCatalog.LevelRead : null;
    }
}
