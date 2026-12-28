// <copyright file="AssignCustomsMrnCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FluentValidation;

namespace FatturaFacile.Application.Customs.TradeCompliance;

/// <summary>Validates <see cref="AssignCustomsMrnCommand"/>.</summary>
public sealed class AssignCustomsMrnCommandValidator : AbstractValidator<AssignCustomsMrnCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AssignCustomsMrnCommandValidator"/> class.</summary>
    public AssignCustomsMrnCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrWhiteSpace(command.Mrn.Value))
            {
                CustomsChecks.Required(context, "mrn");
            }
            else if (!Mrn.IsValid(command.Mrn.Value))
            {
                context.AddFailure("mrn", "The MRN must have 18 to 21 letters and digits.");
            }
        });
    }
}
