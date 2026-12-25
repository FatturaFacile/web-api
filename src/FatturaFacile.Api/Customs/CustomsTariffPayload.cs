// <copyright file="CustomsTariffPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Customs.Tariffs;
using FluentValidation;

namespace FatturaFacile.Api.Customs;

/// <summary>Reads the bodies of the requests of the tariff grids and discounts.</summary>
public static class CustomsTariffPayload
{
    /// <summary>Reads the body of <see cref="SaveCustomsTariffGridCommand"/>.</summary>
    /// <param name="id">The grid to change; <see langword="null"/> to create one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveCustomsTariffGridCommand> GridAsync(Guid? id, JsonElement body, IValidator<SaveCustomsTariffGridCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveCustomsTariffGridCommand
        {
            Id = id,
            Name = reader.ReadString(body, "name"),
            ServiceType = reader.ReadString(body, "service_type"),
            Currency = reader.ReadString(body, "currency"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="AddCustomsTariffRateCommand"/>.</summary>
    /// <param name="id">The grid.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AddCustomsTariffRateCommand> RateAsync(Guid id, JsonElement body, IValidator<AddCustomsTariffRateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AddCustomsTariffRateCommand
        {
            Id = id,
            DestinationCountry = reader.ReadString(body, "destination_country"),
            MinWeightKg = reader.ReadDecimal(body, "min_weight_kg"),
            MaxWeightKg = reader.ReadDecimal(body, "max_weight_kg"),
            MinVolumeM3 = reader.ReadDecimal(body, "min_volume_m3"),
            MaxVolumeM3 = reader.ReadDecimal(body, "max_volume_m3"),
            Basis = reader.ReadString(body, "basis"),
            Rate = reader.ReadDecimal(body, "rate"),
            MinimumCharge = reader.ReadDecimal(body, "minimum_charge"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveCustomsServiceDiscountCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveCustomsServiceDiscountCommand> DiscountAsync(JsonElement body, IValidator<SaveCustomsServiceDiscountCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveCustomsServiceDiscountCommand
        {
            ContactId = reader.ReadGuid(body, "contact_id"),
            ServiceType = reader.ReadString(body, "service_type"),
            DiscountPercent = reader.ReadDecimal(body, "discount_percent"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
