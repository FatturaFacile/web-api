// <copyright file="CaptureBaselineCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Baselines;

/// <summary>Validates <see cref="CaptureBaselineCommand"/>.</summary>
public sealed class CaptureBaselineCommandValidator : AbstractValidator<CaptureBaselineCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CaptureBaselineCommandValidator"/> class.</summary>
    public CaptureBaselineCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "name", new Optional<string?>(command.Name), Presence.Optional, 150));
    }
}
