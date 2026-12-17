// <copyright file="CmmsAssetRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Cmms;
using FluentValidation.Results;

namespace FatturaFacile.Application.Cmms.Assets;

/// <summary>The validation rules of the asset fields.</summary>
public static class CmmsAssetRules
{
    /// <summary>Checks the fields.</summary>
    /// <param name="failures">The collected failures.</param>
    /// <param name="fields">The fields.</param>
    /// <param name="required">The presence of the mandatory fields.</param>
    public static void Check(ICollection<ValidationFailure> failures, CmmsAssetFields fields, Presence required)
    {
        ArgumentNullException.ThrowIfNull(fields);
        ContractRules.OneOf(failures, "asset_level", fields.AssetLevel, required, CmmsVocabulary.Levels);
        ContractRules.Text(failures, "code", fields.Code, required, 60);
        ContractRules.Text(failures, "name", fields.Name, required, 200);
        ContractRules.Text(failures, "description", fields.Description, Presence.Optional, 5000);
        ContractRules.Text(failures, "serial_number", fields.SerialNumber, Presence.Optional, 100);
        ContractRules.Text(failures, "manufacturer", fields.Manufacturer, Presence.Optional, 160);
        ContractRules.Text(failures, "model", fields.Model, Presence.Optional, 160);
        ContractRules.Text(failures, "location", fields.Location, Presence.Optional, 200);
        ContractRules.Text(failures, "department", fields.Department, Presence.Optional, 160);
        ContractRules.Text(failures, "barcode", fields.Barcode, Presence.Optional, 100);
        ContractRules.Text(failures, "meter_unit", fields.MeterUnit, Presence.Optional, 30);
        ContractRules.OneOf(failures, "criticality", fields.Criticality, Presence.RequiredWhenSent, CmmsVocabulary.Criticalities);
        ContractRules.OneOf(failures, "operational_status", fields.OperationalStatus, Presence.RequiredWhenSent, CmmsVocabulary.OperationalStatuses);
        ContractRules.OneOf(failures, "meter_type", fields.MeterType, Presence.Optional, CmmsVocabulary.MeterTypes);
        ContractRules.WholeNumber(failures, "manufacture_year", fields.ManufactureYear, Presence.Optional, 1800);
        if (fields.ManufactureYear.Value > 2200)
        {
            ContractRules.Add(failures, "manufacture_year", "The manufacture year field must not be greater than 2200.");
        }

        AssetRules.DecimalPlaces(failures, "operating_hours_per_day", fields.OperatingHoursPerDay, 2, 0m, 24m);
        if (fields.Specs.Value is { Count: > 100 })
        {
            ContractRules.Add(failures, "specs", "The specs field must not have more than 100 items.");
        }
    }
}
