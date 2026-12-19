// <copyright file="CreateMileageClaimCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Validates <see cref="CreateMileageClaimCommand"/>: the rules of the quote plus the date and the two ends of the journey.</summary>
public sealed class CreateMileageClaimCommandValidator : AbstractValidator<CreateMileageClaimCommand>
{
    private readonly QuoteMileageQueryValidator _journey = new();

    /// <summary>Initializes a new instance of the <see cref="CreateMileageClaimCommandValidator"/> class.</summary>
    public CreateMileageClaimCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var claim = command.Claim;
            foreach (var failure in _journey.Validate(claim).Errors)
            {
                context.AddFailure(failure.PropertyName, failure.ErrorMessage);
            }

            if (claim.ExpenseDate is null)
            {
                context.AddFailure("expense_date", "The expense date field is required.");
            }

            if (string.IsNullOrWhiteSpace(claim.OriginAddress))
            {
                context.AddFailure("origin_address", "The origin address field is required.");
            }

            if (string.IsNullOrWhiteSpace(claim.DestinationAddress))
            {
                context.AddFailure("destination_address", "The destination address field is required.");
            }

            if (claim.VehicleId == Guid.Empty)
            {
                context.AddFailure("vehicle_id", "The vehicle id field must be a valid UUID.");
            }

            if (claim.ProjectId == Guid.Empty)
            {
                context.AddFailure("project_id", "The project id field must be a valid UUID.");
            }
        });
    }
}
