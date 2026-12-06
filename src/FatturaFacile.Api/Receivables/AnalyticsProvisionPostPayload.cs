// <copyright file="AnalyticsProvisionPostPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Receivables.Analytics;
using FluentValidation;

namespace FatturaFacile.Api.Receivables;

/// <summary>
/// The body of "POST receivables/provision/post": an optional "as_of" date and an optional "currency".
/// </summary>
public sealed class AnalyticsProvisionPostPayload
{
    private readonly JsonFieldReader _reader;
    private readonly PostBadDebtProvisionCommand _command;

    private AnalyticsProvisionPostPayload(JsonFieldReader reader, PostBadDebtProvisionCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static AnalyticsProvisionPostPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new PostBadDebtProvisionCommand
        {
            AsOf = reader.ReadDateOnly(body, "as_of"),
            Currency = reader.ReadString(body, "currency"),
        };
        return new AnalyticsProvisionPostPayload(reader, command);
    }

    /// <summary>
    /// Builds the command, failing with every field error when the body has type errors.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <returns>The command.</returns>
    public PostBadDebtProvisionCommand EnsureTypes(IValidator<PostBadDebtProvisionCommand> validator) =>
        _reader.EnsureTypes(_command, validator);
}
