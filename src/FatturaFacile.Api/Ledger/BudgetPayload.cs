// <copyright file="BudgetPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Ledger.Budgets;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// Reads the requests of the budgets (Laravel "LedgerBudgetController"): the JSON bodies of the store and of the line replacement and the
/// query strings of the list, the variance and the rolling forecast. JSON type mistakes are kept for the validation step.
/// </summary>
public static class BudgetPayload
{
    /// <summary>
    /// Reads the body of a store request and validates it.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateLedgerBudgetCommand> ReadStoreAsync(JsonElement body, IValidator<CreateLedgerBudgetCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateLedgerBudgetCommand
        {
            FiscalYearId = reader.ReadGuid(body, "fiscal_year_id").Value,
            Name = reader.ReadString(body, "name").Value,
            Notes = reader.ReadString(body, "notes").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>
    /// Reads the body of a line replacement and validates it.
    /// </summary>
    /// <param name="id">The budget.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SetLedgerBudgetLinesCommand> ReadLinesAsync(Guid id, JsonElement body, IValidator<SetLedgerBudgetLinesCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SetLedgerBudgetLinesCommand { Id = id, Lines = ReadLines(reader, body) };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>
    /// Reads the query string of the list.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <param name="grid">The grid request.</param>
    /// <returns>The list query.</returns>
    public static ListLedgerBudgetsQuery ReadList(IQueryCollection query, GridRequest grid)
    {
        var reader = new LedgerQueryReader(query);
        var year = reader.ReadGuid("fiscal_year_id");
        reader.ThrowIfInvalid();
        return new ListLedgerBudgetsQuery(grid, year);
    }

    /// <summary>
    /// Reads the query string of the variance report.
    /// </summary>
    /// <param name="id">The budget.</param>
    /// <param name="query">The query string.</param>
    /// <returns>The variance query.</returns>
    public static GetLedgerBudgetVarianceQuery ReadVariance(Guid id, IQueryCollection query)
    {
        var reader = new LedgerQueryReader(query);
        var from = reader.ReadInt("period_from");
        var to = reader.ReadInt("period_to");
        var costCenter = reader.ReadGuid("cost_center_id");
        reader.ThrowIfInvalid();
        return new GetLedgerBudgetVarianceQuery(id, from, to, costCenter);
    }

    /// <summary>
    /// Reads the query string of the rolling forecast.
    /// </summary>
    /// <param name="id">The budget.</param>
    /// <param name="query">The query string.</param>
    /// <returns>The forecast query.</returns>
    public static GetLedgerBudgetRollingForecastQuery ReadForecast(Guid id, IQueryCollection query)
    {
        var reader = new LedgerQueryReader(query);
        var asOf = reader.ReadInt("as_of_period");
        var method = reader.ReadString("method");
        reader.ThrowIfInvalid();
        return new GetLedgerBudgetRollingForecastQuery(id, asOf, method);
    }

    private static IReadOnlyList<LedgerBudgetLineInput>? ReadLines(JsonFieldReader reader, JsonElement body)
    {
        var array = reader.ReadArray(body, "lines");
        if (array.Value is not { } elements)
        {
            return null;
        }

        var lines = new List<LedgerBudgetLineInput>(elements.Count);
        for (var index = 0; index < elements.Count; index++)
        {
            var prefix = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
            var element = elements[index];
            lines.Add(new LedgerBudgetLineInput(
                reader.ReadGuid(element, "account_id", prefix + "account_id").Value,
                reader.ReadGuid(element, "cost_center_id", prefix + "cost_center_id").Value,
                reader.ReadInt(element, "period_number", prefix + "period_number").Value,
                reader.ReadDecimal(element, "amount", prefix + "amount").Value));
        }

        return lines;
    }
}
