// <copyright file="DigitalPreservationPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.DigitalPreservation;
using FluentValidation;

namespace FatturaFacile.Api.DigitalPreservation;

/// <summary>Reads the bodies of the requests of the digital preservation batches.</summary>
public static class DigitalPreservationPayload
{
    /// <summary>Reads the body of <see cref="CreatePreservationBatchCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreatePreservationBatchCommand> CreateBatchAsync(JsonElement body, IValidator<CreatePreservationBatchCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreatePreservationBatchCommand(
            reader.ReadString(body, "document_category").Value,
            reader.ReadDateOnly(body, "period_from").Value,
            reader.ReadDateOnly(body, "period_to").Value,
            reader.ReadString(body, "jurisdiction").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SavePreservationConfigurationCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SavePreservationConfigurationCommand> SaveConfigurationAsync(JsonElement body, IValidator<SavePreservationConfigurationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SavePreservationConfigurationCommand(
            reader.ReadString(body, "jurisdiction").Value,
            reader.ReadString(body, "provider").Value,
            reader.ReadStringMap(body, "credentials").Value,
            reader.ReadString(body, "preservation_officer_name").Value,
            reader.ReadString(body, "preservation_officer_tax_code").Value,
            reader.ReadString(body, "tsa_url").Value,
            reader.ReadStringMap(body, "tsa_credentials").Value,
            reader.ReadString(body, "auto_seal_frequency").Value,
            reader.ReadInt(body, "default_retention_years").Value,
            reader.ReadBoolean(body, "is_active").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CreateProcedureDossierCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateProcedureDossierCommand> CreateDossierAsync(JsonElement body, IValidator<CreateProcedureDossierCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateProcedureDossierCommand(
            reader.ReadString(body, "title").Value,
            reader.ReadString(body, "organisation_description").Value,
            reader.ReadString(body, "responsibilities").Value,
            reader.ReadString(body, "process_description").Value,
            reader.ReadString(body, "technical_description").Value,
            reader.ReadString(body, "security_measures").Value,
            reader.ReadString(body, "periodic_check_policy").Value,
            reader.ReadDateOnly(body, "valid_from").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
