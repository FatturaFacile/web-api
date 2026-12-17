// <copyright file="CreateInstrumentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Instruments;

/// <summary>Validates <see cref="CreateInstrumentCommand"/>.</summary>
public sealed class CreateInstrumentCommandValidator : AbstractValidator<CreateInstrumentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateInstrumentCommandValidator"/> class.</summary>
    public CreateInstrumentCommandValidator()
    {
        this.Check((command, failures) => InstrumentRules.Check(failures, command, creating: true));
    }
}
