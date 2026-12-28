// <copyright file="MigrationRowInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.DataMigration;

/// <summary>The body of a staged row correction.</summary>
public sealed record MigrationRowInput
{
    /// <summary>Gets the new values by field.</summary>
    public IReadOnlyDictionary<string, string?>? Values { get; init; }
}
