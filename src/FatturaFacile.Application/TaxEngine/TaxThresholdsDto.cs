// <copyright file="TaxThresholdsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Where the company stands on the two cross-border thresholds.</summary>
/// <param name="OssThresholdExceeded">OSS threshold exceeded.</param>
/// <param name="MailOrderThresholdExceeded">Mail-order threshold exceeded.</param>
/// <param name="EuB2cVolumeEur">EU distance sales in euro.</param>
/// <param name="ChMailOrderVolumeChf">Swiss supplies in francs.</param>
/// <param name="OssVoluntaryOptIn">OSS option.</param>
/// <param name="ChMailOrderOptIn">Mail-order option.</param>
/// <param name="OssThresholdEur">The OSS threshold.</param>
/// <param name="MailOrderThresholdChf">The mail-order threshold.</param>
public sealed record TaxThresholdsDto(
    bool OssThresholdExceeded,
    bool MailOrderThresholdExceeded,
    decimal EuB2cVolumeEur,
    decimal ChMailOrderVolumeChf,
    bool OssVoluntaryOptIn,
    bool ChMailOrderOptIn,
    decimal OssThresholdEur,
    decimal MailOrderThresholdChf);
