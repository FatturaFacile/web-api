// <copyright file="AddContractClauseFallbackCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractAuthoring;
using FluentValidation;

namespace FatturaFacile.Application.ContractAuthoring.Clauses;

/// <summary>
/// Validates <see cref="AddContractClauseFallbackCommand"/> (Laravel "SaveFallbackRequest").
/// </summary>
public sealed class AddContractClauseFallbackCommandValidator : AbstractValidator<AddContractClauseFallbackCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AddContractClauseFallbackCommandValidator"/> class.
    /// </summary>
    public AddContractClauseFallbackCommandValidator()
    {
        _ = RuleFor(c => c.Title).NotEmpty().MaximumLength(ContractClauseFallback.TitleMaxLength);
        _ = RuleFor(c => c.Body).NotEmpty().MaximumLength(ContractAuthoringLimits.BodyMaxLength);
        _ = RuleFor(c => c.Rank).InclusiveBetween(1, ContractAuthoringLimits.MaxFallbackRank).When(c => c.Rank is not null);
    }
}
