// <copyright file="GetRecipientThresholdsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Validates <see cref="GetRecipientThresholdsQuery"/>.</summary>
public sealed class GetRecipientThresholdsQueryValidator : AbstractValidator<GetRecipientThresholdsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetRecipientThresholdsQueryValidator"/> class.</summary>
    public GetRecipientThresholdsQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) => RecipientChecks.Year(context, "year", query.Year));
    }
}
