// <copyright file="StoreOpportunityForecastPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.BoundedContext.Opportunities;
using FluentValidation;

namespace FatturaFacile.Api.SalesBoundedContext;

/// <summary>
/// The body of the "POST /api/v1/sales-bounded-context/opportunities" request, read field by field so that every type error is reported at once.
/// </summary>
public sealed class StoreOpportunityForecastPayload
{
    private readonly JsonFieldReader _reader;
    private readonly StoreOpportunityForecastCommand _command;

    private StoreOpportunityForecastPayload(JsonFieldReader reader, StoreOpportunityForecastCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static StoreOpportunityForecastPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new StoreOpportunityForecastCommand
        {
            DossierId = reader.ReadGuid(body, "dossier_id"),
            LeadId = reader.ReadGuid(body, "lead_id"),
            OpportunityCode = reader.ReadString(body, "opportunity_code"),
            Title = reader.ReadString(body, "title"),
            KanbanStage = reader.ReadString(body, "kanban_stage"),
            WinProbabilityPct = reader.ReadDecimal(body, "win_probability_pct"),
            GrossAmount = reader.ReadDecimal(body, "gross_amount"),
            Currency = reader.ReadString(body, "currency"),
            ForecastCategory = reader.ReadString(body, "forecast_category"),
            SalesQuotaTarget = reader.ReadDecimal(body, "sales_quota_target"),
            OwnerName = reader.ReadString(body, "owner_name"),
            ExpectedCloseDate = reader.ReadDateOnly(body, "expected_close_date"),
        };
        return new StoreOpportunityForecastPayload(reader, command);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<StoreOpportunityForecastCommand> EnsureTypesAsync(IValidator<StoreOpportunityForecastCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
