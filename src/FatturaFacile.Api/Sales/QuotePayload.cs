// <copyright file="QuotePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Quotes;
using FluentValidation;

namespace FatturaFacile.Api.Sales;

/// <summary>
/// The fields of a quote request body, read with partial-update semantics (absent, null or value).
/// </summary>
public sealed class QuotePayload
{
    private readonly JsonFieldReader _reader;
    private readonly SaveQuoteCommand _template;

    private QuotePayload(JsonFieldReader reader, SaveQuoteCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static QuotePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new SaveQuoteCommand
        {
            ContactId = reader.ReadGuid(body, "contact_id"),
            Date = reader.ReadDateOnly(body, "date"),
            Currency = reader.ReadString(body, "currency"),
            Notes = reader.ReadString(body, "notes"),
            Items = QuoteLinePayload.ReadItems(reader, body),
            ValidUntil = reader.ReadDateOnly(body, "valid_until"),
            Status = reader.ReadString(body, "status"),
            CustomText = reader.ReadString(body, "custom_text"),
            RevisionNotes = reader.ReadString(body, "revision_notes"),
            AllowOptionalSelection = reader.ReadBoolean(body, "allow_optional_selection"),
        };
        return new QuotePayload(reader, template);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="command">The command built from this payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SaveQuoteCommand> EnsureTypesAsync(SaveQuoteCommand command, IValidator<SaveQuoteCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(command, validator, cancellationToken);

    /// <summary>
    /// Builds the save command.
    /// </summary>
    /// <param name="id">The quote to update, or <see langword="null"/> to create one.</param>
    /// <returns>The command.</returns>
    public SaveQuoteCommand ToCommand(Guid? id) => _template with { Id = id };
}
