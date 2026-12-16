// <copyright file="SyncDriverVolumesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.IndustrialCosting.Matrix;

/// <summary>Validates <see cref="SyncDriverVolumesCommand"/>.</summary>
public sealed class SyncDriverVolumesCommandValidator : AbstractValidator<SyncDriverVolumesCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SyncDriverVolumesCommandValidator"/> class.</summary>
    public SyncDriverVolumesCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ClmValidation.Whole(failures, "period_year", command.PeriodYear, Presence.Required, 2000, 2100);
            ClmValidation.Whole(failures, "period_month", command.PeriodMonth, Presence.Required, 1, 12);
        });
    }
}
