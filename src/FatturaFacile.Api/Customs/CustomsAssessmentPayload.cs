// <copyright file="CustomsAssessmentPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Customs.Assessments;
using FatturaFacile.Application.Customs.Portal;
using FluentValidation;

namespace FatturaFacile.Api.Customs;

/// <summary>Reads the bodies of the requests of the assessment decisions and of the customs portal.</summary>
public static class CustomsAssessmentPayload
{
    /// <summary>Reads the body of <see cref="RetrieveCustomsAssessmentsCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RetrieveCustomsAssessmentsCommand> RetrieveAsync(JsonElement body, IValidator<RetrieveCustomsAssessmentsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RetrieveCustomsAssessmentsCommand(reader.ReadDateOnly(body, "date_from"), reader.ReadDateOnly(body, "date_to"));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CreateCustomsPortalShipmentRequestCommand"/>.</summary>
    /// <param name="command">The command with the link and the client.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateCustomsPortalShipmentRequestCommand> ShipmentAsync(
        CreateCustomsPortalShipmentRequestCommand command,
        JsonElement body,
        IValidator<CreateCustomsPortalShipmentRequestCommand> validator,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        var reader = new JsonFieldReader();
        var read = command with
        {
            ServiceType = reader.ReadString(body, "service_type"),
            Direction = reader.ReadString(body, "direction"),
            OriginCountry = reader.ReadString(body, "origin_country"),
            DestinationCountry = reader.ReadString(body, "destination_country"),
            GrossWeightKg = reader.ReadDecimal(body, "gross_weight_kg"),
            VolumeM3 = reader.ReadDecimal(body, "volume_m3"),
            Packages = reader.ReadInt(body, "packages"),
            PickupOn = reader.ReadDateOnly(body, "pickup_on"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(read, validator, cancellationToken);
    }
}
