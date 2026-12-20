// <copyright file="PreservationSettingsPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentTrust;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Turns the settings row of the preservation archive into its view.</summary>
public static class PreservationSettingsPresenter
{
    /// <summary>Presents the settings of a company.</summary>
    /// <param name="setting">The row, or <see langword="null"/> when nothing was saved yet.</param>
    /// <returns>The view.</returns>
    public static PreservationSettingsDto Present(PreservationSetting? setting)
    {
        var configured = PreservationSettingsStore.YearsOf(setting);
        return new PreservationSettingsDto
        {
            RetentionYears = PreservationDocumentClasses.All.ToDictionary(c => c, c => configured.GetValueOrDefault(c, PreservationRetention.DefaultYears), StringComparer.Ordinal),
            ConfiguredYears = configured,
            DefaultYears = PreservationRetention.DefaultYears,
            ConfirmedByAccountant = setting?.RetentionConfirmedAt is not null,
            RetentionConfirmedAt = setting?.RetentionConfirmedAt,
            RetentionConfirmedBy = setting?.RetentionConfirmedBy,
            Notes = setting?.Notes,
            Timestamp = new PreservationTimestampSettingsDto
            {
                TsaUrl = setting?.TsaUrl,
                TsaProviderName = setting?.TsaProviderName,
                TsaDeclaredQualified = setting?.TsaDeclaredQualified ?? false,
                HasUsername = !string.IsNullOrEmpty(setting?.TsaUsername),
                HasPassword = !string.IsNullOrEmpty(setting?.TsaPassword),
                Enabled = !string.IsNullOrWhiteSpace(setting?.TsaUrl),
            },
        };
    }
}
