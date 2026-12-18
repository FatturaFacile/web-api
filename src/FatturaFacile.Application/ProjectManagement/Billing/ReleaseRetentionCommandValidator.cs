// <copyright file="ReleaseRetentionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Validates <see cref="ReleaseRetentionCommand"/>.</summary>
public sealed class ReleaseRetentionCommandValidator : AbstractValidator<ReleaseRetentionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ReleaseRetentionCommandValidator"/> class.</summary>
    public ReleaseRetentionCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Amount(failures, "amount", command.Amount, Presence.Optional, 0m, 999_999_999_999m, minExclusive: true);
            ContractRules.Text(failures, "reason", command.Reason, Presence.Optional, 255);
        });
    }
}
