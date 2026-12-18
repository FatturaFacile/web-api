// <copyright file="GeofenceSiteRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Attendance;
using FluentValidation.Results;

namespace FatturaFacile.Application.Attendance;

/// <summary>Validation of <see cref="GeofenceSiteFields"/>.</summary>
public static partial class GeofenceSiteRules
{
    private const int MaximumNetworks = 20;

    [GeneratedRegex("^[A-Za-z0-9._-]+$", RegexOptions.None, matchTimeoutMilliseconds: 200)]
    private static partial Regex CodePattern { get; }

    /// <summary>Checks the fields of a site.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="fields">The fields.</param>
    /// <param name="presence">Whether the main fields are required or only checked when sent.</param>
    public static void Check(ICollection<ValidationFailure> failures, GeofenceSiteFields fields, Presence presence)
    {
        ArgumentNullException.ThrowIfNull(fields);
        ContractRules.Text(failures, "name", fields.Name, presence, 160);
        ContractRules.Text(failures, "code", fields.Code, presence, 40);
        if (fields.Code.Or(fallback: null) is { } code && !CodePattern.IsMatch(code))
        {
            ContractRules.Add(failures, "code", "The code field format is invalid.");
        }

        ContractRules.Text(failures, "address", fields.Address, Presence.Optional, 255);
        ContractRules.OneOf(failures, "country_code", fields.CountryCode, presence, AttJurisdictions.All);
        ContractRules.Amount(failures, "latitude", fields.Latitude, presence, -90m, 90m);
        ContractRules.Amount(failures, "longitude", fields.Longitude, presence, -180m, 180m);
        AttRules.Range(failures, "radius_meters", fields.RadiusMeters, 10, 5000);
        if (fields.AllowedWifiSsids.Or(fallback: null) is { } networks)
        {
            if (networks.Count > MaximumNetworks)
            {
                ContractRules.Add(failures, "allowed_wifi_ssids", "The allowed wifi ssids field must not have more than 20 items.");
            }

            if (networks.Any(n => n.Length > 64))
            {
                ContractRules.Add(failures, "allowed_wifi_ssids", "Each allowed wifi ssid must not be greater than 64 characters.");
            }
        }
    }

}
