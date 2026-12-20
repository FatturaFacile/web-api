// <copyright file="OpenPayslipLinkQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Checks <see cref="OpenPayslipLinkQuery"/>.</summary>
public sealed class OpenPayslipLinkQueryValidator : AbstractValidator<OpenPayslipLinkQuery>
{
    /// <summary>Initializes a new instance of the <see cref="OpenPayslipLinkQueryValidator"/> class.</summary>
    public OpenPayslipLinkQueryValidator()
    {
        _ = RuleFor(q => q.BirthDate).NotNull().WithName("birth_date").WithMessage("The birth date field is required.");
    }
}
