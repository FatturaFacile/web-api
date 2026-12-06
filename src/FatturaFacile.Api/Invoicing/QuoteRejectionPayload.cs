// <copyright file="QuoteRejectionPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Quotes;
using FluentValidation;

namespace FatturaFacile.Api.Invoicing;

/// <summary>
/// The fields of a quote rejection request body ("reason", optional).
/// </summary>
public sealed class QuoteRejectionPayload
{
    private readonly JsonFieldReader _reader;
    private readonly RejectQuoteCommand _template;

    private QuoteRejectionPayload(JsonFieldReader reader, RejectQuoteCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static QuoteRejectionPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new RejectQuoteCommand(Guid.Empty, reader.ReadString(body, "reason").Value);
        return new QuoteRejectionPayload(reader, template);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="id">The quote to reject.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<RejectQuoteCommand> EnsureTypesAsync(Guid id, IValidator<RejectQuoteCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_template with { Id = id }, validator, cancellationToken);
}
