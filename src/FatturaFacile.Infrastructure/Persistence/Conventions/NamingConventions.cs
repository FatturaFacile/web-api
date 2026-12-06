// <copyright file="NamingConventions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Conventions;

/// <summary>
/// Applies the snake_case column naming of the Laravel schema to every mapped property, identical on SQLite and
/// PostgreSQL.
/// </summary>
public static class NamingConventions
{
    /// <summary>
    /// Converts a CLR member name to snake_case; a leading underscore of a backing field is dropped.
    /// </summary>
    /// <param name="name">The member name.</param>
    /// <returns>The snake_case name.</returns>
    public static string ToSnakeCase(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return JsonNamingPolicy.SnakeCaseLower.ConvertName(name.TrimStart('_'));
    }

    /// <summary>
    /// Sets the snake_case column name of every property whose column name was not configured explicitly.
    /// </summary>
    /// <param name="modelBuilder">The model builder.</param>
    public static void ApplySnakeCaseColumns(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                var current = property.GetColumnName();
                if (string.Equals(current, property.Name, StringComparison.Ordinal))
                {
                    property.SetColumnName(ToSnakeCase(property.Name));
                }
            }
        }
    }
}
