// <copyright file="SetCustomsQuoteStatusCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FluentValidation;

namespace FatturaFacile.Application.Customs.Quotes;

/// <summary>Validates <see cref="SetCustomsQuoteStatusCommand"/>.</summary>
public sealed class SetCustomsQuoteStatusCommandValidator : AbstractValidator<SetCustomsQuoteStatusCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SetCustomsQuoteStatusCommandValidator"/> class.</summary>
    public SetCustomsQuoteStatusCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrWhiteSpace(command.Status.Value))
            {
                CustomsChecks.Required(context, "status");
                return;
            }

            CustomsChecks.OneOf(context, "status", command.Status, CustomsQuoteStatuses.Assignable);
        });
    }
}
