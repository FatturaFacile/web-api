// <copyright file="RaiseNcrCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.GoodsReceiving;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.GoodsReceiving.Quality;

/// <summary>
/// Validates <see cref="RaiseNcrCommand"/>: a known severity, the lengths of the texts and a positive quantity.
/// </summary>
public sealed class RaiseNcrCommandValidator : AbstractValidator<RaiseNcrCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RaiseNcrCommandValidator"/> class.
    /// </summary>
    public RaiseNcrCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            ContractRules.OneOf(failures, "severity", command.Severity, Presence.Required, NcrSeverities.All);
            ContractRules.Text(failures, "title", command.Title, Presence.Optional, RaiseNcrCommand.TitleMaxLength);
            ContractRules.Text(failures, "description", command.Description, Presence.Optional, RaiseNcrCommand.DescriptionMaxLength);
            ContractRules.Amount(failures, "quantity", command.Quantity, Presence.Optional, 0m, RaiseNcrCommand.MaxQuantity, minExclusive: true);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
