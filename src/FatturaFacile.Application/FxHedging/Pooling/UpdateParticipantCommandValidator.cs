// <copyright file="UpdateParticipantCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>Validates <see cref="UpdateParticipantCommand"/>.</summary>
public sealed class UpdateParticipantCommandValidator : AbstractValidator<UpdateParticipantCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateParticipantCommandValidator"/> class.</summary>
    public UpdateParticipantCommandValidator()
    {
        this.Check((command, failures) => ParticipantRules.CheckChange(failures, command));
    }
}
