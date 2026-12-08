// <copyright file="SupplierIntegrationPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sdi.Integration;
using FluentValidation;

namespace FatturaFacile.Api.Sdi;

/// <summary>
/// The fields of an integration self-invoice request.
/// </summary>
public sealed class SupplierIntegrationPayload
{
    private readonly JsonFieldReader _reader;
    private readonly GenerateSupplierIntegrationCommand _template;

    private SupplierIntegrationPayload(JsonFieldReader reader, GenerateSupplierIntegrationCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static SupplierIntegrationPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new GenerateSupplierIntegrationCommand(
            Guid.Empty,
            reader.ReadString(body, "supply_kind").Value,
            reader.ReadDateOnly(body, "date").Value,
            reader.ReadDecimal(body, "tax_rate").Value,
            reader.ReadString(body, "vat_nature").Value,
            reader.ReadString(body, "description").Value,
            reader.ReadString(body, "notes").Value);
        return new SupplierIntegrationPayload(reader, template);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="command">The command built from this payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<GenerateSupplierIntegrationCommand> EnsureTypesAsync(GenerateSupplierIntegrationCommand command, IValidator<GenerateSupplierIntegrationCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(command, validator, cancellationToken);

    /// <summary>
    /// Builds the command.
    /// </summary>
    /// <param name="id">The received document.</param>
    /// <returns>The command.</returns>
    public GenerateSupplierIntegrationCommand ToCommand(Guid id) => _template with { Id = id };
}
