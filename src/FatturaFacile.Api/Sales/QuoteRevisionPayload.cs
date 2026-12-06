// <copyright file="QuoteRevisionPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Quotes;
using FluentValidation;

namespace FatturaFacile.Api.Sales;

/// <summary>
/// The fields of a quote revision request body (every field is optional).
/// </summary>
public sealed class QuoteRevisionPayload
{
    private readonly JsonFieldReader _reader;
    private readonly ReviseQuoteCommand _template;

    private QuoteRevisionPayload(JsonFieldReader reader, ReviseQuoteCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body; an absent body reads as an empty one.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static QuoteRevisionPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new ReviseQuoteCommand(Guid.Empty)
        {
            Date = reader.ReadDateOnly(body, "date"),
            ValidUntil = reader.ReadDateOnly(body, "valid_until"),
            Notes = reader.ReadString(body, "notes"),
            CustomText = reader.ReadString(body, "custom_text"),
            RevisionNotes = reader.ReadString(body, "revision_notes"),
            Items = QuoteLinePayload.ReadItems(reader, body),
        };
        return new QuoteRevisionPayload(reader, template);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="command">The command built from this payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<ReviseQuoteCommand> EnsureTypesAsync(ReviseQuoteCommand command, IValidator<ReviseQuoteCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(command, validator, cancellationToken);

    /// <summary>
    /// Builds the revise command.
    /// </summary>
    /// <param name="id">The quote to revise.</param>
    /// <returns>The command.</returns>
    public ReviseQuoteCommand ToCommand(Guid id) => _template with { Id = id };
}
