// <copyright file="RejectWarrantyClaimCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Returns.Claims;

/// <summary>
/// Validates <see cref="RejectWarrantyClaimCommand"/> (Laravel "ReasonRequest").
/// </summary>
public sealed class RejectWarrantyClaimCommandValidator : AbstractValidator<RejectWarrantyClaimCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RejectWarrantyClaimCommandValidator"/> class.
    /// </summary>
    public RejectWarrantyClaimCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            ContractRules.Text(failures, "reason", command.Reason, Presence.Required, RejectWarrantyClaimCommand.ReasonMaxLength);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
