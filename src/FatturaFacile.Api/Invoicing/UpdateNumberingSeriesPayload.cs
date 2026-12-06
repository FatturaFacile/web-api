// <copyright file="UpdateNumberingSeriesPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.NumberingSeries;
using FluentValidation;

namespace FatturaFacile.Api.Invoicing;

/// <summary>
/// The fields of a numbering series update request body, read with partial-update semantics.
/// </summary>
public sealed class UpdateNumberingSeriesPayload
{
    private readonly JsonFieldReader _reader;
    private readonly UpdateNumberingSeriesCommand _template;

    private UpdateNumberingSeriesPayload(JsonFieldReader reader, UpdateNumberingSeriesCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static UpdateNumberingSeriesPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new UpdateNumberingSeriesCommand(Guid.Empty)
        {
            Prefix = reader.ReadString(body, "prefix"),
            Padding = reader.ReadInt(body, "padding"),
            NextNumber = reader.ReadInt(body, "next_number"),
        };
        return new UpdateNumberingSeriesPayload(reader, template);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="id">The series to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<UpdateNumberingSeriesCommand> EnsureTypesAsync(Guid id, IValidator<UpdateNumberingSeriesCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_template with { Id = id }, validator, cancellationToken);
}
