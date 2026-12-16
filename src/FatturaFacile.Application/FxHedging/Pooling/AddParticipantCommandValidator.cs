// <copyright file="AddParticipantCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>Validates <see cref="AddParticipantCommand"/>.</summary>
public sealed class AddParticipantCommandValidator : AbstractValidator<AddParticipantCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AddParticipantCommandValidator"/> class.</summary>
    public AddParticipantCommandValidator()
    {
        this.Check((command, failures) => ParticipantRules.CheckNew(failures, command));
    }
}
