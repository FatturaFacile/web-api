// <copyright file="TransitionContractClauseCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractAuthoring;
using FluentValidation;

namespace FatturaFacile.Application.ContractAuthoring.Clauses;

/// <summary>
/// Validates <see cref="TransitionContractClauseCommand"/> (Laravel "ClauseStatusRequest").
/// </summary>
public sealed class TransitionContractClauseCommandValidator : AbstractValidator<TransitionContractClauseCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TransitionContractClauseCommandValidator"/> class.
    /// </summary>
    public TransitionContractClauseCommandValidator()
    {
        _ = RuleFor(c => c.Status).NotEmpty().Must(status => status is null || ContractClauseStatuses.All.Contains(status, StringComparer.Ordinal))
            .WithMessage("The selected status is invalid.");
    }
}
