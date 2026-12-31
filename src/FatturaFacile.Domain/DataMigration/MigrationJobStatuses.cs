// <copyright file="MigrationJobStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DataMigration;

/// <summary>The states of a migration job.</summary>
public static class MigrationJobStatuses
{
    /// <summary>The file is staged.</summary>
    public const string Uploaded = "Uploaded";

    /// <summary>The columns are mapped.</summary>
    public const string Mapped = "Mapped";

    /// <summary>The last dry run passed.</summary>
    public const string DryRunValidated = "DryRunValidated";

    /// <summary>The rows are written.</summary>
    public const string Completed = "Completed";

    /// <summary>The written records were removed.</summary>
    public const string RolledBack = "RolledBack";
}
