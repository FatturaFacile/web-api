// <copyright file="AcceptWarrantyClaimCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Returns.Claims;

/// <summary>
/// Validates <see cref="AcceptWarrantyClaimCommand"/> (Laravel "ClaimAcceptRequest").
/// </summary>
public sealed class AcceptWarrantyClaimCommandValidator : AbstractValidator<AcceptWarrantyClaimCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AcceptWarrantyClaimCommandValidator"/> class.
    /// </summary>
    public AcceptWarrantyClaimCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, AcceptWarrantyClaimCommand.NotesMaxLength);
            _ = ContractRules.Filled(failures, "override_validity", command.OverrideValidity, Presence.Optional);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
