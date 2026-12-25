// <copyright file="SaveBranchAssignmentsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Validates <see cref="SaveBranchAssignmentsCommand"/>.</summary>
public sealed class SaveBranchAssignmentsCommandValidator : AbstractValidator<SaveBranchAssignmentsCommand>
{
    private const int MaxAssignments = 500;

    /// <summary>Initializes a new instance of the <see cref="SaveBranchAssignmentsCommandValidator"/> class.</summary>
    public SaveBranchAssignmentsCommandValidator()
    {
        _ = RuleFor(c => c.Assignments).Custom((assignments, context) =>
            {
                if (assignments is null)
                {
                    context.AddFailure("assignments", "The assignments field must be present.");
                }
                else if (assignments.Count > MaxAssignments)
                {
                    context.AddFailure("assignments", "The assignments field must not have more than 500 items.");
                }
            });
    }
}
