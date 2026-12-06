// <copyright file="OpenItemSkontoTermsPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Payables;
using FluentValidation;

namespace FatturaFacile.Api.Payables;

/// <summary>
/// The body of the override of the cash discount terms of an open item: skonto_percentage and skonto_days, both always present.
/// </summary>
public sealed class OpenItemSkontoTermsPayload
{
    private readonly JsonFieldReader _reader;
    private readonly SetOpenItemSkontoTermsCommand _template;

    private OpenItemSkontoTermsPayload(JsonFieldReader reader, SetOpenItemSkontoTermsCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static OpenItemSkontoTermsPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new SetOpenItemSkontoTermsCommand(Guid.Empty)
        {
            SkontoPercentage = reader.ReadDecimal(body, "skonto_percentage"),
            SkontoDays = reader.ReadInt(body, "skonto_days"),
        };
        return new OpenItemSkontoTermsPayload(reader, template);
    }

    /// <summary>
    /// Builds the command once the types and the rules are checked.
    /// </summary>
    /// <param name="itemId">The open item.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SetOpenItemSkontoTermsCommand> EnsureTypesAsync(Guid itemId, IValidator<SetOpenItemSkontoTermsCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_template with { ItemId = itemId }, validator, cancellationToken);
}
