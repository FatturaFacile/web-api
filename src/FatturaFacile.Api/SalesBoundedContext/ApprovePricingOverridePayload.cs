// <copyright file="ApprovePricingOverridePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.BoundedContext.PricingGuardrails;
using FluentValidation;

namespace FatturaFacile.Api.SalesBoundedContext;

/// <summary>
/// The body of the "POST /api/v1/sales-bounded-context/pricing-guardrails/{id}/approve-override" request, read field by field so that every type error is reported at once.
/// </summary>
public sealed class ApprovePricingOverridePayload
{
    private readonly JsonFieldReader _reader;
    private readonly ApprovePricingOverrideCommand _command;

    private ApprovePricingOverridePayload(JsonFieldReader reader, ApprovePricingOverrideCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="id">The identifier of the record.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static ApprovePricingOverridePayload Parse(JsonElement body, Guid id)
    {
        var reader = new JsonFieldReader();
        var command = new ApprovePricingOverrideCommand
        {
            Id = id,
            Reason = reader.ReadString(body, "reason"),
        };
        return new ApprovePricingOverridePayload(reader, command);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<ApprovePricingOverrideCommand> EnsureTypesAsync(IValidator<ApprovePricingOverrideCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
