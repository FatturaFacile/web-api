// <copyright file="ScanExpiringCertificationsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.TimeRules;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>Validates <see cref="ScanExpiringCertificationsCommand"/>.</summary>
public sealed class ScanExpiringCertificationsCommandValidator : AbstractValidator<ScanExpiringCertificationsCommand>
{
    /// <summary>The longest horizon, in days.</summary>
    public const int MaximumDays = 3650;

    /// <summary>Initializes a new instance of the <see cref="ScanExpiringCertificationsCommandValidator"/> class.</summary>
    public ScanExpiringCertificationsCommandValidator()
    {
        this.Check<ScanExpiringCertificationsCommand>((command, failures) =>
            TimeRulesValidation.Whole(failures, "within_days", command.WithinDays, Presence.Optional, 0, MaximumDays));
    }
}
