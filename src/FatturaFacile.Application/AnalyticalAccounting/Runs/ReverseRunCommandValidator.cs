// <copyright file="ReverseRunCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>Validates <see cref="ReverseRunCommand"/> (Laravel "RunRequest").</summary>
public sealed class ReverseRunCommandValidator : AbstractValidator<ReverseRunCommand>
{
    private const int MaxReason = 255;

    /// <summary>Initializes a new instance of the <see cref="ReverseRunCommandValidator"/> class.</summary>
    public ReverseRunCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "reason", command.Reason, Presence.Optional, MaxReason));
    }
}
