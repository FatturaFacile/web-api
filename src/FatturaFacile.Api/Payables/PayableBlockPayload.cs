// <copyright file="PayableBlockPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Payables;
using FluentValidation;

namespace FatturaFacile.Api.Payables;

/// <summary>
/// The body of the block endpoint: kind (dispute or block) and reason.
/// </summary>
public sealed class PayableBlockPayload
{
    private readonly JsonFieldReader _reader;
    private readonly BlockPayableItemCommand _template;

    private PayableBlockPayload(JsonFieldReader reader, BlockPayableItemCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static PayableBlockPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new BlockPayableItemCommand(Guid.Empty)
        {
            Kind = reader.ReadString(body, "kind"),
            Reason = reader.ReadString(body, "reason"),
        };
        return new PayableBlockPayload(reader, template);
    }

    /// <summary>
    /// Builds the command once the types and the rules are checked.
    /// </summary>
    /// <param name="itemId">The item of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<BlockPayableItemCommand> EnsureTypesAsync(Guid itemId, IValidator<BlockPayableItemCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_template with { ItemId = itemId }, validator, cancellationToken);
}
