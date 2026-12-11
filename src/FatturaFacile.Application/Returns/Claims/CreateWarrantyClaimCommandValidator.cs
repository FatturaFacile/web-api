// <copyright file="CreateWarrantyClaimCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Returns;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Returns.Claims;

/// <summary>
/// Validates <see cref="CreateWarrantyClaimCommand"/> (Laravel "WarrantyClaimRequest").
/// </summary>
public sealed class CreateWarrantyClaimCommandValidator : AbstractValidator<CreateWarrantyClaimCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateWarrantyClaimCommandValidator"/> class.
    /// </summary>
    public CreateWarrantyClaimCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            _ = ContractRules.Filled(failures, "warranty_id", command.WarrantyId, Presence.Required);
            _ = ContractRules.Filled(failures, "rma_id", command.RmaId, Presence.Optional);
            _ = ContractRules.Filled(failures, "claim_date", command.ClaimDate, Presence.Optional);
            ContractRules.Text(failures, "description", command.Description, Presence.Required, WarrantyClaim.DescriptionMaxLength);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
