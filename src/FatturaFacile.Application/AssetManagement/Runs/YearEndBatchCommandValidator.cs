// <copyright file="YearEndBatchCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Runs;

/// <summary>Validates <see cref="YearEndBatchCommand"/> (Laravel "ExecuteYearEndBatchRequest").</summary>
public sealed class YearEndBatchCommandValidator : AbstractValidator<YearEndBatchCommand>
{
    private const int FirstYear = 1900;
    private const int LastYear = 2200;

    /// <summary>Initializes a new instance of the <see cref="YearEndBatchCommandValidator"/> class.</summary>
    public YearEndBatchCommandValidator()
    {
        this.Check((command, failures) => ClmValidation.Whole(failures, "year", command.Year, Presence.Required, FirstYear, LastYear));
    }
}
