// <copyright file="MatchBankLinePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Banking.Statements;
using FluentValidation;

namespace FatturaFacile.Api.Banking;

/// <summary>
/// The fields of a manual match request body.
/// </summary>
public sealed class MatchBankLinePayload
{
    private readonly JsonFieldReader _reader;
    private readonly MatchBankLineCommand _template;

    private MatchBankLinePayload(JsonFieldReader reader, MatchBankLineCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static MatchBankLinePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new MatchBankLineCommand(Guid.Empty)
        {
            InvoiceId = reader.ReadGuid(body, "invoice_id"),
            DifferenceHandling = reader.ReadString(body, "difference_handling"),
        };
        return new MatchBankLinePayload(reader, template);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="lineId">The line.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<MatchBankLineCommand> EnsureTypesAsync(Guid lineId, IValidator<MatchBankLineCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_template with { LineId = lineId }, validator, cancellationToken);
}
