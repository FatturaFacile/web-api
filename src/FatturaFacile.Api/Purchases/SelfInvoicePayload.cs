// <copyright file="SelfInvoicePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Purchases.PassiveInvoices;
using FluentValidation;

namespace FatturaFacile.Api.Purchases;

/// <summary>
/// The fields of a self-invoice request body.
/// </summary>
public sealed class SelfInvoicePayload
{
    private readonly JsonFieldReader _reader;
    private readonly CreateSelfInvoiceCommand _template;

    private SelfInvoicePayload(JsonFieldReader reader, CreateSelfInvoiceCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static SelfInvoicePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new CreateSelfInvoiceCommand(
            Guid.Empty,
            reader.ReadString(body, "document_type").Value,
            reader.ReadDateOnly(body, "date").Value,
            reader.ReadDecimal(body, "tax_rate").Value,
            reader.ReadString(body, "vat_nature").Value,
            reader.ReadString(body, "description").Value,
            reader.ReadString(body, "notes").Value);
        return new SelfInvoicePayload(reader, template);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="command">The command built from this payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CreateSelfInvoiceCommand> EnsureTypesAsync(CreateSelfInvoiceCommand command, IValidator<CreateSelfInvoiceCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(command, validator, cancellationToken);

    /// <summary>
    /// Builds the command.
    /// </summary>
    /// <param name="id">The received document the self-invoice regularizes.</param>
    /// <returns>The command.</returns>
    public CreateSelfInvoiceCommand ToCommand(Guid id) => _template with { Id = id };
}
