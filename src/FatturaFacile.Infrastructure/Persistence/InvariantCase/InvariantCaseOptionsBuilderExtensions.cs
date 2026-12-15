// <copyright file="InvariantCaseOptionsBuilderExtensions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace FatturaFacile.Infrastructure.Persistence.InvariantCase;

/// <summary>
/// Registration of the invariant case translation on the context options.
/// </summary>
public static class InvariantCaseOptionsBuilderExtensions
{
    /// <summary>
    /// Translates <see cref="string.ToUpperInvariant"/> and <see cref="string.ToLowerInvariant"/> in queries.
    /// </summary>
    /// <param name="options">The options builder.</param>
    /// <returns>The same builder.</returns>
    public static DbContextOptionsBuilder UseInvariantCaseTranslation(this DbContextOptionsBuilder options)
    {
        ArgumentNullException.ThrowIfNull(options);
        ((IDbContextOptionsBuilderInfrastructure)options).AddOrUpdateExtension(new InvariantCaseOptionsExtension());
        return options;
    }
}
