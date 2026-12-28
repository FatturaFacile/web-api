// <copyright file="DataAccessActions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Siem;

/// <summary>The operations on personal data that are journaled.</summary>
public static class DataAccessActions
{
    /// <summary>The "Read" value.</summary>
    public const string Read = "Read";

    /// <summary>The "Update" value.</summary>
    public const string Update = "Update";

    /// <summary>The "Delete" value.</summary>
    public const string Delete = "Delete";

    /// <summary>The "Export" value.</summary>
    public const string Export = "Export";

    /// <summary>The longest value.</summary>
    public const int MaxLength = 40;

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Read, Update, Delete, Export];
}
