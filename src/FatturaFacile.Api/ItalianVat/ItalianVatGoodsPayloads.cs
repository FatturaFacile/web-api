// <copyright file="ItalianVatGoodsPayloads.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ItalianVat.Goods;
using FluentValidation;

namespace FatturaFacile.Api.ItalianVat;

/// <summary>
/// Reads the body of the third-party goods endpoint.
/// </summary>
public static class ItalianVatGoodsPayloads
{
    /// <summary>Reads the body of a movement.</summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordItalianVatGoodsMovementCommand> ReadMovementAsync(JsonElement body, IValidator<RecordItalianVatGoodsMovementCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordItalianVatGoodsMovementCommand
        {
            SectionId = reader.ReadGuid(body, "section_id").Value,
            MovementDate = reader.ReadDateOnly(body, "movement_date").Value,
            MovementType = reader.ReadString(body, "movement_type").Value,
            ContactId = reader.ReadGuid(body, "contact_id").Value,
            Description = reader.ReadString(body, "description").Value,
            Unit = reader.ReadString(body, "unit").Value,
            Quantity = reader.ReadDecimal(body, "quantity").Value,
            Value = reader.ReadDecimal(body, "value").Value,
            DocumentNumber = reader.ReadString(body, "document_number").Value,
            DocumentDate = reader.ReadDateOnly(body, "document_date").Value,
            Notes = reader.ReadString(body, "notes").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
