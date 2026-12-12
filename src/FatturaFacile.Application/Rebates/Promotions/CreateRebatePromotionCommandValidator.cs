// <copyright file="CreateRebatePromotionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Rebates.Promotions;

/// <summary>
/// Validates <see cref="CreateRebatePromotionCommand"/>, worded like the Laravel "PromotionRequest" of a POST.
/// </summary>
public sealed class CreateRebatePromotionCommandValidator : AbstractValidator<CreateRebatePromotionCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateRebatePromotionCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The checks that need the database.</param>
    public CreateRebatePromotionCommandValidator(RebatePromotionLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) => RebatePromotionRules.Check(failures, command, creating: true));
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckAsync(failures, command, ignoredPromotion: null, cancellationToken));
    }
}
