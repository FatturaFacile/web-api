// <copyright file="TransferPricingRunPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.TransferPricing;
using FluentValidation;

namespace FatturaFacile.Api.TransferPricing;

/// <summary>Reads the bodies of the requests of the allocation runs.</summary>
public static class TransferPricingRunPayload
{
    /// <summary>Reads the body of <see cref="PreviewRunQuery"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<PreviewRunQuery> PreviewAsync(JsonElement body, IValidator<PreviewRunQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new PreviewRunQuery(Run(reader, body)), validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CreateRunCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateRunCommand> CreateAsync(JsonElement body, IValidator<CreateRunCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new CreateRunCommand(Run(reader, body)), validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="ReclassifyRunLineCommand"/>.</summary>
    /// <param name="id">The run.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReclassifyRunLineCommand> ReclassifyAsync(Guid id, JsonElement body, IValidator<ReclassifyRunLineCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new ReclassifyRunLineCommand(id, Override(reader, body, string.Empty)), validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="ReverseRunCommand"/>.</summary>
    /// <param name="id">The run.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReverseRunCommand> ReverseAsync(Guid id, JsonElement body, IValidator<ReverseRunCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new ReverseRunCommand(id, reader.ReadString(body, "reason").Value), validator, cancellationToken);
    }

    private static RunOverrideInput Override(JsonFieldReader reader, JsonElement body, string prefix) => new(
        reader.ReadString(body, "source_reference_id", prefix + "source_reference_id").Value,
        reader.ReadString(body, "classification", prefix + "classification").Value,
        reader.ReadString(body, "note", prefix + "note").Value);

    private static RunInput Run(JsonFieldReader reader, JsonElement body)
    {
        List<RunOverrideInput>? overrides = null;
        if (reader.ReadArray(body, "overrides").Value is { } items)
        {
            overrides = [];
            for (var index = 0; index < items.Count; index++)
            {
                overrides.Add(Override(reader, items[index], string.Create(CultureInfo.InvariantCulture, $"overrides.{index}.")));
            }
        }

        return new RunInput(
            reader.ReadDateOnly(body, "period_start").Value,
            reader.ReadDateOnly(body, "period_end").Value,
            reader.ReadString(body, "period_kind").Value,
            reader.ReadNullableGuidList(body, "agreement_ids").Value,
            reader.ReadDecimal(body, "exchange_rate").Value,
            reader.ReadString(body, "currency").Value,
            reader.ReadString(body, "notes").Value,
            overrides);
    }
}
