// <copyright file="FxRevaluationPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.FxRevaluations;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// Reads the requests of the FX revaluation of open items (Laravel "OpenItemFxRevaluationController").
/// </summary>
public static class FxRevaluationPayload
{
    /// <summary>
    /// Reads the body of a revaluation run ("revaluation_date", "currency") and validates it.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RunFxRevaluationCommand> ReadRunAsync(JsonElement body, IValidator<RunFxRevaluationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RunFxRevaluationCommand
        {
            RevaluationDate = reader.ReadDateOnly(body, "revaluation_date").Value,
            Currency = reader.ReadString(body, "currency").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>
    /// Reads the "revaluation_date" filter of the list.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The date, or <see langword="null"/>.</returns>
    /// <exception cref="Application.Exceptions.RequestValidationException">The date is malformed.</exception>
    public static DateOnly? ReadDate(IQueryCollection query)
    {
        var reader = new LedgerQueryReader(query);
        var date = reader.ReadDate("revaluation_date");
        reader.ThrowIfInvalid();
        return date;
    }
}
