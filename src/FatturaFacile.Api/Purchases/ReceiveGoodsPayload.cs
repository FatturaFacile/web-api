// <copyright file="ReceiveGoodsPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Purchases.GoodsReceipts;
using FluentValidation;

namespace FatturaFacile.Api.Purchases;

/// <summary>
/// The fields of a goods receipt request body: the received quantity per order line (all the open quantities when omitted).
/// </summary>
public sealed class ReceiveGoodsPayload
{
    private readonly JsonFieldReader _reader;
    private readonly ReceiveGoodsCommand _template;

    private ReceiveGoodsPayload(JsonFieldReader reader, ReceiveGoodsCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static ReceiveGoodsPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new ReceiveGoodsCommand(
            Guid.Empty,
            reader.ReadDecimalMap(body, "lines").Value,
            reader.ReadDateOnly(body, "date").Value,
            reader.ReadString(body, "notes").Value);
        return new ReceiveGoodsPayload(reader, template);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="command">The command built from this payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<ReceiveGoodsCommand> EnsureTypesAsync(ReceiveGoodsCommand command, IValidator<ReceiveGoodsCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(command, validator, cancellationToken);

    /// <summary>
    /// Builds the command.
    /// </summary>
    /// <param name="orderId">The order the goods are received against.</param>
    /// <returns>The command.</returns>
    public ReceiveGoodsCommand ToCommand(Guid orderId) => _template with { OrderId = orderId };
}
