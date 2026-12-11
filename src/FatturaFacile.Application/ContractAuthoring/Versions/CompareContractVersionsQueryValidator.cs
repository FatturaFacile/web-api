// <copyright file="CompareContractVersionsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ContractAuthoring.Versions;

/// <summary>
/// Validates <see cref="CompareContractVersionsQuery"/>: both version numbers are required and start at 1.
/// </summary>
public sealed class CompareContractVersionsQueryValidator : AbstractValidator<CompareContractVersionsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CompareContractVersionsQueryValidator"/> class.
    /// </summary>
    public CompareContractVersionsQueryValidator()
    {
        _ = RuleFor(q => q.From).NotNull().GreaterThanOrEqualTo(1);
        _ = RuleFor(q => q.To).NotNull().GreaterThanOrEqualTo(1);
    }
}
