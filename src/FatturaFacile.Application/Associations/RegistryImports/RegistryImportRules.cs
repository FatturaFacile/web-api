// <copyright file="RegistryImportRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.RegistryImports;

/// <summary>The vocabulary of the registry import.</summary>
public static class RegistryImportRules
{
    /// <summary>The batch waits for the confirmation.</summary>
    public const string Preview = "preview";

    /// <summary>The batch has been applied.</summary>
    public const string Committed = "committed";

    /// <summary>People already registered are left as they are.</summary>
    public const string Skip = "skip";

    /// <summary>People already registered are updated with the file.</summary>
    public const string Update = "update";

    /// <summary>Gets the columns the file may carry.</summary>
    public static IReadOnlyList<string> Columns { get; } =
        ["first_name", "last_name", "email", "phone", "tax_code", "birth_date", "birth_place", "gender", "registry_type"];
}
