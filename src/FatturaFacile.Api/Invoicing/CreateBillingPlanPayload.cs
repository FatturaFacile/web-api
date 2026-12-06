// <copyright file="CreateBillingPlanPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.BillingPlans;
using FluentValidation;

namespace FatturaFacile.Api.Invoicing;

/// <summary>
/// The fields of the request that creates a billing plan, read with absent, null or value semantics.
/// </summary>
public sealed class CreateBillingPlanPayload
{
    private readonly JsonFieldReader _reader;
    private readonly CreateBillingPlanCommand _template;

    private CreateBillingPlanPayload(JsonFieldReader reader, CreateBillingPlanCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static CreateBillingPlanPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new CreateBillingPlanCommand
        {
            SalesOrderId = reader.ReadGuid(body, "sales_order_id"),
            Items = reader.ReadArray(body, "items").Select((item, index) => ReadItem(reader, item, index)),
        };
        return new CreateBillingPlanPayload(reader, template);
    }

    /// <summary>
    /// Builds the command, refusing the type errors found while reading.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CreateBillingPlanCommand> EnsureTypesAsync(IValidator<CreateBillingPlanCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_template, validator, cancellationToken);

    private static BillingPlanItemInput ReadItem(JsonFieldReader reader, JsonElement item, int index)
    {
        var key = "items." + index.ToString(CultureInfo.InvariantCulture);
        return new BillingPlanItemInput(
            reader.ReadString(item, "name", key + ".name"),
            reader.ReadDecimal(item, "percentage", key + ".percentage"),
            reader.ReadDecimal(item, "amount", key + ".amount"),
            reader.ReadDateOnly(item, "target_date", key + ".target_date"),
            reader.ReadGuid(item, "milestone_id", key + ".milestone_id"));
    }
}
