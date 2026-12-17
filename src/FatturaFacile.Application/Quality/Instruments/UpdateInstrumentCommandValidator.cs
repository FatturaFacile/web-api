// <copyright file="UpdateInstrumentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Instruments;

/// <summary>Validates <see cref="UpdateInstrumentCommand"/>.</summary>
public sealed class UpdateInstrumentCommandValidator : AbstractValidator<UpdateInstrumentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateInstrumentCommandValidator"/> class.</summary>
    public UpdateInstrumentCommandValidator()
    {
        this.Check((command, failures) => InstrumentRules.Check(failures, command, creating: false));
    }
}
