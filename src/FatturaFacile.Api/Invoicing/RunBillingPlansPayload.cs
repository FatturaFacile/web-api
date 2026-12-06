// <copyright file="RunBillingPlansPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.BillingPlans;
using FluentValidation;

namespace FatturaFacile.Api.Invoicing;

/// <summary>
/// The fields of the request that runs the billing plans, read with absent, null or value semantics.
/// </summary>
public sealed class RunBillingPlansPayload
{
    private readonly JsonFieldReader _reader;
    private readonly RunBillingPlansCommand _template;

    private RunBillingPlansPayload(JsonFieldReader reader, RunBillingPlansCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static RunBillingPlansPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new RunBillingPlansCommand { UpToDate = reader.ReadDateOnly(body, "up_to_date") };
        return new RunBillingPlansPayload(reader, template);
    }

    /// <summary>
    /// Builds the command, refusing the type errors found while reading.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<RunBillingPlansCommand> EnsureTypesAsync(IValidator<RunBillingPlansCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_template, validator, cancellationToken);
}
