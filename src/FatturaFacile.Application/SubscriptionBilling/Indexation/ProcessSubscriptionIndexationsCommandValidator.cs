// <copyright file="ProcessSubscriptionIndexationsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.SubscriptionBilling.Indexation;

/// <summary>
/// Validates <see cref="ProcessSubscriptionIndexationsCommand"/>: the only field is an optional date, whose type the body reader checks.
/// </summary>
public sealed class ProcessSubscriptionIndexationsCommandValidator : AbstractValidator<ProcessSubscriptionIndexationsCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ProcessSubscriptionIndexationsCommandValidator"/> class.
    /// </summary>
    public ProcessSubscriptionIndexationsCommandValidator()
    {
        this.Check((_, _) => { });
    }
}
