// <copyright file="CountryReturnErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Ledger.CountryReturns;

/// <summary>
/// The refusals of the national VAT returns and exports, with the codes the translations use.
/// </summary>
public static class CountryReturnErrors
{
    /// <summary>
    /// The code of a SII book type that does not exist.
    /// </summary>
    public const string SiiTypeNotFound = "ledger_sii_type_not_found";

    /// <summary>
    /// Creates the refusal of a SII book type that does not exist.
    /// </summary>
    /// <param name="type">The type that was asked for.</param>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException UnknownSiiType(string type) =>
        new(SiiTypeNotFound, $"The SII book [{type}] does not exist.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["type"] = type });
}
