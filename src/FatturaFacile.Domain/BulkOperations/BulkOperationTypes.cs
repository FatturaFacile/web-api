// <copyright file="BulkOperationTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.BulkOperations;

/// <summary>The types of bulk operations.</summary>
public static class BulkOperationTypes
{
    /// <summary>A file import.</summary>
    public const string Import = "import";

    /// <summary>A file export.</summary>
    public const string Export = "export";

    /// <summary>A change of many records.</summary>
    public const string BulkUpdate = "bulk_update";

    /// <summary>A merge of duplicate records.</summary>
    public const string Merge = "merge";

    /// <summary>Gets every type.</summary>
    public static IReadOnlyList<string> All { get; } = [Import, Export, BulkUpdate, Merge];
}
