// <copyright file="RecordCalibrationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Instruments;

/// <summary>Validates <see cref="RecordCalibrationCommand"/>.</summary>
public sealed class RecordCalibrationCommandValidator : AbstractValidator<RecordCalibrationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RecordCalibrationCommandValidator"/> class.</summary>
    public RecordCalibrationCommandValidator()
    {
        this.Check((command, failures) => InstrumentRules.Check(failures, command));
    }
}
