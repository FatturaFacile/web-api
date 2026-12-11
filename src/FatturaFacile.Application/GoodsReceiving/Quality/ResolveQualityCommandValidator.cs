// <copyright file="ResolveQualityCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.GoodsReceiving;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.GoodsReceiving.Quality;

/// <summary>
/// Validates <see cref="ResolveQualityCommand"/>: the outcome is one of the three outcomes, the quantity is positive.
/// </summary>
public sealed class ResolveQualityCommandValidator : AbstractValidator<ResolveQualityCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ResolveQualityCommandValidator"/> class.
    /// </summary>
    public ResolveQualityCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            ContractRules.OneOf(failures, "outcome", command.Outcome, Presence.Required, QualityOutcomes.All);
            ContractRules.Amount(failures, "quantity", command.Quantity, Presence.Optional, 0m, ResolveQualityCommand.MaxQuantity, minExclusive: true);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, ResolveQualityCommand.NotesMaxLength);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
