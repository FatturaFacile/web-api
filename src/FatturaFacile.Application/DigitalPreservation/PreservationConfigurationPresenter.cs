// <copyright file="PreservationConfigurationPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DigitalPreservation;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Builds the view of the digital preservation configuration.</summary>
public static class PreservationConfigurationPresenter
{
    /// <summary>The default retention of a company that never saved the configuration, in years.</summary>
    public const int DefaultYears = 10;

    /// <summary>Builds the view of a configuration; a company that never saved one gets the defaults.</summary>
    /// <param name="configuration">The configuration, or <see langword="null"/>.</param>
    /// <returns>The view.</returns>
    public static PreservationConfigurationDto Present(PreservationConfiguration? configuration) =>
        configuration is null
            ? new PreservationConfigurationDto(
                PreservationJurisdictionModes.Italy,
                PreservationProviders.Local,
                HasCredentials: false,
                PreservationOfficerName: null,
                PreservationOfficerTaxCode: null,
                TsaUrl: null,
                HasTsaCredentials: false,
                PreservationAutoSealFrequencies.Manual,
                DefaultYears,
                IsActive: false)
            : new PreservationConfigurationDto(
                configuration.Jurisdiction,
                configuration.Provider,
                !string.IsNullOrEmpty(configuration.Credentials),
                configuration.PreservationOfficerName,
                configuration.PreservationOfficerTaxCode,
                configuration.TsaUrl,
                !string.IsNullOrEmpty(configuration.TsaCredentials),
                configuration.AutoSealFrequency,
                configuration.DefaultRetentionYears,
                configuration.IsActive);

    /// <summary>Describes a view for the audit ledger.</summary>
    /// <param name="view">The view.</param>
    /// <returns>The values, without any secret.</returns>
    public static IReadOnlyDictionary<string, object?> Describe(PreservationConfigurationDto view)
    {
        ArgumentNullException.ThrowIfNull(view);
        return new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["jurisdiction"] = view.Jurisdiction,
            ["provider"] = view.Provider,
            ["has_credentials"] = view.HasCredentials,
            ["preservation_officer_name"] = view.PreservationOfficerName,
            ["tsa_url"] = view.TsaUrl,
            ["has_tsa_credentials"] = view.HasTsaCredentials,
            ["auto_seal_frequency"] = view.AutoSealFrequency,
            ["default_retention_years"] = view.DefaultRetentionYears,
            ["is_active"] = view.IsActive,
        };
    }
}
