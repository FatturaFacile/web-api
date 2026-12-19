// <copyright file="FrontierPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.PayrollManagement;
using FluentValidation;

namespace FatturaFacile.Api.PayrollManagement;

/// <summary>Reads the query strings and the bodies of the frontier endpoints of the payroll module.</summary>
public static class FrontierPayload
{
    /// <summary>Reads the year, the regime and the search text of a query string and builds a request.</summary>
    /// <typeparam name="T">The request type.</typeparam>
    /// <param name="query">The query string.</param>
    /// <param name="create">Builds the request from the filter.</param>
    /// <param name="validator">The request validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request.</returns>
    public static Task<T> FilteredAsync<T>(IQueryCollection query, Func<FrontierFilter, T> create, IValidator<T> validator, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(create);
        var source = query.ToJsonObject();
        var reader = new JsonFieldReader();
        var filter = new FrontierFilter(
            reader.ReadInt(source, "year").Value,
            reader.ReadString(source, "regime").Value,
            reader.ReadString(source, "search").Value);
        return reader.EnsureTypesAsync(create(filter), validator, cancellationToken);
    }

    /// <summary>Reads the year, the exchange rate and the other income of the query string and, when there is one, of the JSON body, and builds a request.</summary>
    /// <typeparam name="T">The request type.</typeparam>
    /// <param name="request">The HTTP request.</param>
    /// <param name="create">Builds the request from the options.</param>
    /// <param name="validator">The request validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request.</returns>
    public static Task<T> StatementAsync<T>(HttpRequest request, Func<FrontierStatementOptions, T> create, IValidator<T> validator, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(create);
        return StatementCoreAsync(request, create, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveFrontierProfileCommand"/>.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveFrontierProfileCommand> ProfileAsync(Guid employeeId, JsonElement body, IValidator<SaveFrontierProfileCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveFrontierProfileCommand
        {
            EmployeeId = employeeId,
            Year = reader.ReadInt(body, "year"),
            Regime = reader.ReadString(body, "regime"),
            StatusValidFrom = reader.ReadDateOnly(body, "status_valid_from"),
            ContinuousEmploymentSince = reader.ReadDateOnly(body, "continuous_employment_since"),
            EmploymentInterrupted = reader.ReadBoolean(body, "employment_interrupted"),
            ResidenceMunicipalityIstat = reader.ReadString(body, "residence_municipality_istat"),
            ReturnsDaily = reader.ReadBoolean(body, "returns_daily"),
            WorkCanton = reader.ReadString(body, "work_canton"),
            SwissPermitType = reader.ReadString(body, "swiss_permit_type"),
            Apply80PercentBasis = reader.ReadBoolean(body, "apply_80_percent_basis"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveFrontierMunicipalityCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveFrontierMunicipalityCommand> MunicipalityAsync(JsonElement body, IValidator<SaveFrontierMunicipalityCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveFrontierMunicipalityCommand
        {
            IstatCode = reader.ReadString(body, "istat_code").Value,
            Name = reader.ReadString(body, "name").Value,
            Province = reader.ReadString(body, "province"),
            DistanceKm = reader.ReadDecimal(body, "distance_km"),
            InBorderZone = reader.ReadBoolean(body, "in_border_zone"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SimulateArt165Query"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<SimulateArt165Query> SimulationAsync(JsonElement body, IValidator<SimulateArt165Query> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new SimulateArt165Query(
            reader.ReadInt(body, "year").Value,
            reader.ReadDecimal(body, "gross_income_chf").Value,
            reader.ReadDecimal(body, "social_contributions_chf").Value,
            reader.ReadDecimal(body, "swiss_tax_paid_chf").Value,
            reader.ReadDecimal(body, "exchange_rate").Value,
            reader.ReadDecimal(body, "other_income_eur").Value);
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    private static async Task<T> StatementCoreAsync<T>(HttpRequest request, Func<FrontierStatementOptions, T> create, IValidator<T> validator, CancellationToken cancellationToken)
    {
        var values = request.Query.ToDictionary(pair => pair.Key, pair => (object?)pair.Value.LastOrDefault(), StringComparer.Ordinal);
        if (request.ContentLength is > 0 && request.HasJsonContentType())
        {
            var body = await ReadBodyAsync(request, cancellationToken).ConfigureAwait(false);
            if (body.ValueKind == JsonValueKind.Object)
            {
                using var properties = body.EnumerateObject();
                foreach (var property in properties)
                {
                    values[property.Name] = property.Value;
                }
            }
        }

        var source = JsonSerializer.SerializeToElement(values);
        var reader = new JsonFieldReader();
        var options = new FrontierStatementOptions(
            reader.ReadInt(source, "year").Value,
            reader.ReadDecimal(source, "exchange_rate").Value,
            reader.ReadDecimal(source, "other_income_eur").Value);
        return await reader.EnsureTypesAsync(create(options), validator, cancellationToken).ConfigureAwait(false);
    }

    private static async Task<JsonElement> ReadBodyAsync(HttpRequest request, CancellationToken cancellationToken)
    {
        var document = await JsonDocument.ParseAsync(request.Body, cancellationToken: cancellationToken).ConfigureAwait(false);
        using (document)
        {
            return document.RootElement.Clone();
        }
    }
}
