// <copyright file="CategorizeBankLinePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Banking.Statements;
using FluentValidation;

namespace FatturaFacile.Api.Banking;

/// <summary>
/// The fields of a categorise request body.
/// </summary>
public sealed class CategorizeBankLinePayload
{
    private readonly JsonFieldReader _reader;
    private readonly CategorizeBankLineCommand _template;

    private CategorizeBankLinePayload(JsonFieldReader reader, CategorizeBankLineCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static CategorizeBankLinePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new CategorizeBankLineCommand(Guid.Empty)
        {
            Category = reader.ReadString(body, "category"),
            LedgerAccountCode = reader.ReadString(body, "ledger_account_code"),
            Notes = reader.ReadString(body, "notes"),
        };
        return new CategorizeBankLinePayload(reader, template);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="lineId">The line.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CategorizeBankLineCommand> EnsureTypesAsync(Guid lineId, IValidator<CategorizeBankLineCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_template with { LineId = lineId }, validator, cancellationToken);
}
