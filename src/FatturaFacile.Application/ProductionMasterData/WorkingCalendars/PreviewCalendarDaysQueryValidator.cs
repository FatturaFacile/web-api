// <copyright file="PreviewCalendarDaysQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProductionMasterData.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProductionMasterData.WorkingCalendars;

/// <summary>Validates the preview window.</summary>
public sealed class PreviewCalendarDaysQueryValidator : AbstractValidator<PreviewCalendarDaysQuery>
{
    /// <summary>Initializes a new instance of the <see cref="PreviewCalendarDaysQueryValidator"/> class.</summary>
    public PreviewCalendarDaysQueryValidator()
    {
        this.Check((query, failures) => MasterDataRules.Window(failures, query.From, query.To));
    }
}
