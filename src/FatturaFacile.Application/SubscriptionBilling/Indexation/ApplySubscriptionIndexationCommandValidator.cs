// <copyright file="ApplySubscriptionIndexationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.SubscriptionBilling.Indexation;

/// <summary>
/// Validates <see cref="ApplySubscriptionIndexationCommand"/>: the only field is an optional date, whose type the body reader checks.
/// </summary>
public sealed class ApplySubscriptionIndexationCommandValidator : AbstractValidator<ApplySubscriptionIndexationCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ApplySubscriptionIndexationCommandValidator"/> class.
    /// </summary>
    public ApplySubscriptionIndexationCommandValidator()
    {
        this.Check((_, _) => { });
    }
}
