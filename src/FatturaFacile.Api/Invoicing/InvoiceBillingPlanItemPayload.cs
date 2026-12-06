// <copyright file="InvoiceBillingPlanItemPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.BillingPlans;
using FluentValidation;

namespace FatturaFacile.Api.Invoicing;

/// <summary>
/// The fields of the request that invoices an item of a billing plan, read with absent, null or value semantics.
/// </summary>
public sealed class InvoiceBillingPlanItemPayload
{
    private readonly JsonFieldReader _reader;
    private readonly InvoiceBillingPlanItemCommand _template;

    private InvoiceBillingPlanItemPayload(JsonFieldReader reader, InvoiceBillingPlanItemCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static InvoiceBillingPlanItemPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new InvoiceBillingPlanItemCommand(Guid.Empty, Guid.Empty) { Overrides = BillingOverridesReader.Read(reader, body) };
        return new InvoiceBillingPlanItemPayload(reader, template);
    }

    /// <summary>
    /// Builds the command, refusing the type errors found while reading.
    /// </summary>
    /// <param name="planId">The billing plan identifier.</param>
    /// <param name="itemId">The item identifier.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<InvoiceBillingPlanItemCommand> EnsureTypesAsync(Guid planId, Guid itemId, IValidator<InvoiceBillingPlanItemCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_template with { PlanId = planId, ItemId = itemId }, validator, cancellationToken);
}
