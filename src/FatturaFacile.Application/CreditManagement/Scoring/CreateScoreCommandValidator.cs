// <copyright file="CreateScoreCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.CreditManagement.Scoring;

/// <summary>Validates <see cref="CreateScoreCommand"/>.</summary>
public sealed class CreateScoreCommandValidator : AbstractValidator<CreateScoreCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateScoreCommandValidator"/> class.</summary>
    public CreateScoreCommandValidator()
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "customer_id", command.CustomerId, Presence.Required);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 2000);
            foreach (var (code, value) in command.ManualInputs.Value ?? new Dictionary<string, decimal>(StringComparer.Ordinal))
            {
                if (value is < 0m or > 100m)
                {
                    ContractRules.Add(failures, "manual_inputs." + code, "The manual_inputs." + code + " field must be between 0 and 100.");
                }
            }
        });
    }
}
