// <copyright file="ItemsDisputePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Receivables.Items;
using FluentValidation;

namespace FatturaFacile.Api.Receivables;

/// <summary>
/// The body of the dispute endpoint: disputed (boolean) and reason.
/// </summary>
public sealed class ItemsDisputePayload
{
    private readonly JsonFieldReader _reader;
    private readonly DisputeReceivableItemCommand _template;

    private ItemsDisputePayload(JsonFieldReader reader, DisputeReceivableItemCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static ItemsDisputePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new DisputeReceivableItemCommand(Guid.Empty)
        {
            Disputed = reader.ReadBoolean(body, "disputed"),
            Reason = reader.ReadString(body, "reason"),
        };
        return new ItemsDisputePayload(reader, template);
    }

    /// <summary>
    /// Builds the command once the types and the rules are checked.
    /// </summary>
    /// <param name="itemId">The item of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<DisputeReceivableItemCommand> EnsureTypesAsync(Guid itemId, IValidator<DisputeReceivableItemCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_template with { ItemId = itemId }, validator, cancellationToken);
}
