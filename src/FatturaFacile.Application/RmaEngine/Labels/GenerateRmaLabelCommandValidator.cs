// <copyright file="GenerateRmaLabelCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.RmaEngine;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.RmaEngine.Labels;

/// <summary>
/// Validates <see cref="GenerateRmaLabelCommand"/> (Laravel "GenerateLabelRequest").
/// </summary>
public sealed class GenerateRmaLabelCommandValidator : AbstractValidator<GenerateRmaLabelCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GenerateRmaLabelCommandValidator"/> class.
    /// </summary>
    public GenerateRmaLabelCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            ContractRules.OneOf(failures, "carrier_code", command.CarrierCode, Presence.Required, RmaEngineCarriers.All);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
