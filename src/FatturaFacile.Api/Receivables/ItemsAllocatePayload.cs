// <copyright file="ItemsAllocatePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Receivables.Items;
using FluentValidation;

namespace FatturaFacile.Api.Receivables;

/// <summary>
/// The body of the allocate endpoint: a list of allocations.
/// </summary>
public sealed class ItemsAllocatePayload
{
    private readonly JsonFieldReader _reader;
    private readonly AllocateReceivablesCommand _template;

    private ItemsAllocatePayload(JsonFieldReader reader, AllocateReceivablesCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static ItemsAllocatePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new AllocateReceivablesCommand
        {
            Allocations = reader.ReadArray(body, "allocations").Select((line, index) => ReadLine(reader, line, index)),
        };
        return new ItemsAllocatePayload(reader, template);
    }

    /// <summary>
    /// Builds the command once the types and the rules are checked.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<AllocateReceivablesCommand> EnsureTypesAsync(IValidator<AllocateReceivablesCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_template, validator, cancellationToken);

    private static AllocationLineInput ReadLine(JsonFieldReader reader, JsonElement line, int index)
    {
        var key = "allocations." + index.ToString(CultureInfo.InvariantCulture);
        return new AllocationLineInput(
            reader.ReadGuid(line, "receivable_item_id", key + ".receivable_item_id").Value,
            reader.ReadString(line, "type", key + ".type").Value,
            reader.ReadDecimal(line, "amount", key + ".amount").Value,
            reader.ReadDateOnly(line, "value_date", key + ".value_date").Value,
            reader.ReadGuid(line, "source_id", key + ".source_id").Value,
            reader.ReadString(line, "reference", key + ".reference").Value,
            reader.ReadString(line, "notes", key + ".notes").Value);
    }
}
