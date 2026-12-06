// <copyright file="CreateNumberingSeriesPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.NumberingSeries;
using FluentValidation;

namespace FatturaFacile.Api.Invoicing;

/// <summary>
/// The fields of a numbering series creation request body.
/// </summary>
public sealed class CreateNumberingSeriesPayload
{
    private readonly JsonFieldReader _reader;
    private readonly CreateNumberingSeriesCommand _command;

    private CreateNumberingSeriesPayload(JsonFieldReader reader, CreateNumberingSeriesCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static CreateNumberingSeriesPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new CreateNumberingSeriesCommand
        {
            DocumentType = reader.ReadString(body, "document_type"),
            FiscalYear = reader.ReadInt(body, "fiscal_year"),
            Prefix = reader.ReadString(body, "prefix"),
            Padding = reader.ReadInt(body, "padding"),
            NextNumber = reader.ReadInt(body, "next_number"),
        };
        return new CreateNumberingSeriesPayload(reader, command);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CreateNumberingSeriesCommand> EnsureTypesAsync(IValidator<CreateNumberingSeriesCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
