// <copyright file="LineCompetencePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Purchases.SupplierInvoices;
using FluentValidation;

namespace FatturaFacile.Api.Purchases;

/// <summary>
/// The fields of a line competence period request body.
/// </summary>
public sealed class LineCompetencePayload
{
    private readonly JsonFieldReader _reader;
    private readonly UpdateLineCompetenceCommand _template;

    private LineCompetencePayload(JsonFieldReader reader, UpdateLineCompetenceCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static LineCompetencePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new UpdateLineCompetenceCommand(
            Guid.Empty,
            Guid.Empty,
            reader.ReadDateOnly(body, "competence_start_date").Value,
            reader.ReadDateOnly(body, "competence_end_date").Value);
        return new LineCompetencePayload(reader, template);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="command">The command built from this payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<UpdateLineCompetenceCommand> EnsureTypesAsync(UpdateLineCompetenceCommand command, IValidator<UpdateLineCompetenceCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(command, validator, cancellationToken);

    /// <summary>
    /// Builds the command.
    /// </summary>
    /// <param name="invoiceId">The received document.</param>
    /// <param name="lineId">The line.</param>
    /// <returns>The command.</returns>
    public UpdateLineCompetenceCommand ToCommand(Guid invoiceId, Guid lineId) => _template with { InvoiceId = invoiceId, LineId = lineId };
}
