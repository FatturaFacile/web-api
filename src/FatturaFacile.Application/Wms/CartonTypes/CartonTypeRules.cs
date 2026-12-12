// <copyright file="CartonTypeRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.CartonTypes;

/// <summary>
/// The field rules of the carton type form, worded like the Laravel "CartonTypeRequest". A creation requires the core fields, a change
/// only validates the fields it sends.
/// </summary>
public static class CartonTypeRules
{
    private const decimal MaxDimension = 9_999m;
    private const decimal MaxWeight = 99_999m;
    private const decimal MaxCost = 999_999m;

    /// <summary>Checks the form.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The form.</param>
    /// <param name="creating">Whether the carton type is created (the core fields are required) or changed.</param>
    public static void Check(ICollection<ValidationFailure> failures, ICartonTypeBody body, bool creating)
    {
        ArgumentNullException.ThrowIfNull(body);
        var presence = creating ? Presence.Required : Presence.RequiredWhenSent;
        ContractRules.Text(failures, "code", body.Code, presence, CartonType.CodeMaxLength);
        WmsRules.CodeFormat(failures, "code", body.Code);
        ContractRules.Text(failures, "name", body.Name, presence, CartonType.NameMaxLength);
        ContractRules.Amount(failures, "length_cm", body.LengthCm, presence, 0m, MaxDimension, minExclusive: true);
        ContractRules.Amount(failures, "width_cm", body.WidthCm, presence, 0m, MaxDimension, minExclusive: true);
        ContractRules.Amount(failures, "height_cm", body.HeightCm, presence, 0m, MaxDimension, minExclusive: true);
        ContractRules.Amount(failures, "tare_weight_kg", body.TareWeightKg, presence, 0m, MaxWeight);
        ContractRules.Amount(failures, "max_weight_kg", body.MaxWeightKg, Presence.Optional, 0m, MaxWeight, minExclusive: true);
        ContractRules.Amount(failures, "unit_cost", body.UnitCost, Presence.Optional, 0m, MaxCost);
    }
}
