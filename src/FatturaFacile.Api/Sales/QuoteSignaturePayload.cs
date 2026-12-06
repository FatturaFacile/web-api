// <copyright file="QuoteSignaturePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Quotes;
using FluentValidation;

namespace FatturaFacile.Api.Sales;

/// <summary>
/// The fields of a quote signature request body.
/// </summary>
public sealed class QuoteSignaturePayload
{
    private readonly JsonFieldReader _reader;
    private readonly SignQuoteCommand _template;

    private QuoteSignaturePayload(JsonFieldReader reader, SignQuoteCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static QuoteSignaturePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new SignQuoteCommand(
            Guid.Empty,
            reader.ReadString(body, "signed_by").Value,
            ReadSignature(reader, body));
        return new QuoteSignaturePayload(reader, template);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="command">The command built from this payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SignQuoteCommand> EnsureTypesAsync(SignQuoteCommand command, IValidator<SignQuoteCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(command, validator, cancellationToken);

    /// <summary>
    /// Builds the sign command.
    /// </summary>
    /// <param name="id">The quote to sign.</param>
    /// <returns>The command.</returns>
    public SignQuoteCommand ToCommand(Guid id) => _template with { Id = id };

    private static string? ReadSignature(JsonFieldReader reader, JsonElement body) =>
        reader.ReadString(body, "signature_base64").Value;
}
