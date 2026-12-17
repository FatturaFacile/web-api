// <copyright file="ProductionPlanningPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ProductionPlanning;
using FluentValidation;

namespace FatturaFacile.Api.ProductionPlanning;

/// <summary>Reads the bodies of the planning endpoints.</summary>
public static class ProductionPlanningPayload
{
    /// <summary>Reads the body of an MRP run.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RunMrpCommand> RunAsync(JsonElement body, IValidator<RunMrpCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RunMrpCommand
        {
            HorizonStartDate = reader.ReadDateOnly(body, "horizon_start_date"),
            HorizonEndDate = reader.ReadDateOnly(body, "horizon_end_date"),
            RunType = reader.ReadString(body, "run_type"),
            ItemIds = reader.ReadStringList(body, "item_ids"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a reschedule.</summary>
    /// <param name="id">The planned order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReschedulePlannedOrderCommand> RescheduleAsync(Guid id, JsonElement body, IValidator<ReschedulePlannedOrderCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ReschedulePlannedOrderCommand
        {
            Id = id,
            StartDate = reader.ReadDateOnly(body, "start_date"),
            DueDate = reader.ReadDateOnly(body, "due_date"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a procurement link.</summary>
    /// <param name="id">The planned order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<LinkProcurementCommand> LinkAsync(Guid id, JsonElement body, IValidator<LinkProcurementCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new LinkProcurementCommand
        {
            Id = id,
            ProcurementDocumentType = reader.ReadString(body, "procurement_document_type"),
            ProcurementDocumentId = reader.ReadGuid(body, "procurement_document_id"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a forecast.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateForecastCommand> ForecastAsync(JsonElement body, IValidator<CreateForecastCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateForecastCommand
        {
            MfgItemId = reader.ReadGuid(body, "mfg_item_id"),
            ForecastDate = reader.ReadDateOnly(body, "forecast_date"),
            Quantity = reader.ReadDecimal(body, "quantity"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
