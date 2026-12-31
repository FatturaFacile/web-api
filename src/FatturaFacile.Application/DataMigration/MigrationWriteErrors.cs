// <copyright file="MigrationWriteErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Names the row a commit failed on. The whole commit is rolled back.</summary>
public static class MigrationWriteErrors
{
    /// <summary>Builds the failure of a row.</summary>
    /// <param name="index">The row number.</param>
    /// <param name="message">The reason.</param>
    /// <returns>The exception.</returns>
    public static RequestValidationException Row(int index, string message) =>
        RequestValidationException.ForField("rows." + index.ToString(System.Globalization.CultureInfo.InvariantCulture), message);

    /// <summary>Runs the write of a row, naming it when the record is refused.</summary>
    /// <typeparam name="T">The type of the created value.</typeparam>
    /// <param name="index">The row number.</param>
    /// <param name="write">The write.</param>
    /// <returns>What the write returns.</returns>
    /// <exception cref="RequestValidationException">The record of the row is refused.</exception>
    public static Task<T> GuardAsync<T>(int index, Func<Task<T>> write)
    {
        ArgumentNullException.ThrowIfNull(write);
        return GuardCoreAsync(index, write);
    }

    private static async Task<T> GuardCoreAsync<T>(int index, Func<Task<T>> write)
    {
        try
        {
            return await write().ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is (DomainException or ArgumentException) and not RequestValidationException)
        {
            throw Row(index, exception.Message);
        }
    }
}
