// <copyright file="TopUpRetainerCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Retainer;

/// <summary>Validates <see cref="TopUpRetainerCommand"/>.</summary>
public sealed class TopUpRetainerCommandValidator : AbstractValidator<TopUpRetainerCommand>
{
    /// <summary>Initializes a new instance of the <see cref="TopUpRetainerCommandValidator"/> class.</summary>
    public TopUpRetainerCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Amount(failures, "hours", command.Hours, Presence.Optional, 0m, 99_999_999m);
            ContractRules.Amount(failures, "amount", command.Amount, Presence.Optional, 0m, 999_999_999_999m);
            ContractRules.Text(failures, "note", command.Note, Presence.Optional, 255);
        });
    }
}
