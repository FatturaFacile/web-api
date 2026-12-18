// <copyright file="ReopenTimeClosingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Validates <see cref="ReopenTimeClosingCommand"/>.</summary>
public sealed class ReopenTimeClosingCommandValidator : AbstractValidator<ReopenTimeClosingCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ReopenTimeClosingCommandValidator"/> class.</summary>
    public ReopenTimeClosingCommandValidator()
    {
        this.Check<ReopenTimeClosingCommand>((command, failures) => TimeRulesValidation.Reason(failures, command.Reason));
    }
}
