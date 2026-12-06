// <copyright file="LedgerAsOfPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The optional "as_of" date of the scheduled journal runs (Laravel "LedgerAsOfRequest"); the body may be empty.
/// </summary>
public static class LedgerAsOfPayload
{
    /// <summary>
    /// Reads the "as_of" date.
    /// </summary>
    /// <param name="body">The JSON body, or an undefined element when there is none.</param>
    /// <returns>The date, or <see langword="null"/> for today in the tenant time zone.</returns>
    /// <exception cref="RequestValidationException">The date is not a valid date.</exception>
    public static DateOnly? Read(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var asOf = reader.ReadDateOnly(body, "as_of").Value;
        return reader.TypeErrors.Count > 0 ? throw new RequestValidationException(reader.TypeErrors) : asOf;
    }
}
