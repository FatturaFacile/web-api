// <copyright file="DeclarationOfIntentPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.DeclarationsOfIntent;
using FluentValidation;

namespace FatturaFacile.Api.Invoicing;

/// <summary>
/// The fields of a declaration of intent request body.
/// </summary>
public sealed class DeclarationOfIntentPayload
{
    private readonly JsonFieldReader _reader;
    private readonly SaveDeclarationOfIntentCommand _template;

    private DeclarationOfIntentPayload(JsonFieldReader reader, SaveDeclarationOfIntentCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static DeclarationOfIntentPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new SaveDeclarationOfIntentCommand
        {
            ContactId = reader.ReadGuid(body, "contact_id"),
            Direction = reader.ReadString(body, "direction"),
            ProtocolNumber = reader.ReadString(body, "protocol_number"),
            ReceiptDate = reader.ReadDateOnly(body, "receipt_date"),
            Year = reader.ReadInt(body, "year"),
            PlafondAmount = reader.ReadDecimal(body, "plafond_amount"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
            Notes = reader.ReadString(body, "notes"),
        };
        return new DeclarationOfIntentPayload(reader, template);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="id">The declaration to rewrite, or <see langword="null"/> to create one.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SaveDeclarationOfIntentCommand> EnsureTypesAsync(Guid? id, IValidator<SaveDeclarationOfIntentCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_template with { Id = id }, validator, cancellationToken);
}
