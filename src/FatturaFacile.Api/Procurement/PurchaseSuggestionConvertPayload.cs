// <copyright file="PurchaseSuggestionConvertPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.Suggestions;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// Reads the JSON body of "POST /procurement/purchase-suggestions/convert": the suggestions to order.
/// </summary>
public sealed class PurchaseSuggestionConvertPayload
{
    private readonly JsonFieldReader _reader;
    private readonly IReadOnlyList<Guid>? _ids;

    private PurchaseSuggestionConvertPayload(JsonFieldReader reader, IReadOnlyList<Guid>? ids)
    {
        _reader = reader;
        _ids = ids;
    }

    /// <summary>
    /// Reads the body; an item that is not a UUID becomes <see cref="Guid.Empty"/>, which no suggestion has.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static PurchaseSuggestionConvertPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var values = reader.ReadStringList(body, "suggestion_ids").Value;
        return new PurchaseSuggestionConvertPayload(reader, values is null ? null : [.. values.Select(v => Guid.TryParse(v, out var id) ? id : Guid.Empty)]);
    }

    /// <summary>
    /// Builds the command, failing with every field error at once.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<ConvertPurchaseSuggestionsCommand> EnsureAsync(IValidator<ConvertPurchaseSuggestionsCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new ConvertPurchaseSuggestionsCommand(_ids), validator, cancellationToken);
}
