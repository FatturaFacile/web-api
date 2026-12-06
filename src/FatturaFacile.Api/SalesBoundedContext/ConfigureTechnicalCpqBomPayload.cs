// <copyright file="ConfigureTechnicalCpqBomPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.BoundedContext.CpqConfigurations;
using FluentValidation;

namespace FatturaFacile.Api.SalesBoundedContext;

/// <summary>
/// The body of the "POST /api/v1/sales-bounded-context/cpq-configurations" request, read field by field so that every type error is reported at once.
/// </summary>
public sealed class ConfigureTechnicalCpqBomPayload
{
    private readonly JsonFieldReader _reader;
    private readonly ConfigureTechnicalCpqBomCommand _command;

    private ConfigureTechnicalCpqBomPayload(JsonFieldReader reader, ConfigureTechnicalCpqBomCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static ConfigureTechnicalCpqBomPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new ConfigureTechnicalCpqBomCommand
        {
            DossierId = reader.ReadGuid(body, "dossier_id"),
            QuoteId = reader.ReadGuid(body, "quote_id"),
            ConfigurationCode = reader.ReadString(body, "configuration_code"),
            ProductFamily = reader.ReadString(body, "product_family"),
            SelectedOptions = reader.ReadStructure(body, "selected_options"),
            SuperBomItems = reader.ReadStructure(body, "super_bom_items"),
            RoutingOperations = reader.ReadStructure(body, "routing_operations"),
            DiscountPct = reader.ReadDecimal(body, "discount_pct"),
            Currency = reader.ReadString(body, "currency"),
        };
        return new ConfigureTechnicalCpqBomPayload(reader, command);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<ConfigureTechnicalCpqBomCommand> EnsureTypesAsync(IValidator<ConfigureTechnicalCpqBomCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
