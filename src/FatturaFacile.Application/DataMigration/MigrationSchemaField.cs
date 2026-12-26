// <copyright file="MigrationSchemaField.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataMigration;

/// <summary>One field of a target entity.</summary>
/// <param name="Field">The field name, also the template header.</param>
/// <param name="Required">Whether a value is mandatory.</param>
/// <param name="Type">How the value is checked.</param>
/// <param name="Sample">The value of the template row.</param>
/// <param name="MaxLength">The longest accepted text.</param>
/// <param name="Aliases">The headers that also name the field.</param>
public sealed record MigrationSchemaField(string Field, bool Required, MigrationFieldType Type, string Sample, int MaxLength, IReadOnlyList<string> Aliases)
{
    /// <summary>Gets the accepted values of a choice.</summary>
    public IReadOnlyList<string> Accepted { get; init; } = [];
}
