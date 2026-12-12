// <copyright file="UpdateRebatePromotionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Rebates.Promotions;

/// <summary>
/// Validates <see cref="UpdateRebatePromotionCommand"/>, worded like the Laravel "PromotionRequest" of a PUT.
/// </summary>
public sealed class UpdateRebatePromotionCommandValidator : AbstractValidator<UpdateRebatePromotionCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateRebatePromotionCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The checks that need the database.</param>
    public UpdateRebatePromotionCommandValidator(RebatePromotionLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) => RebatePromotionRules.Check(failures, command, creating: false));
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckAsync(failures, command, command.PromotionId, cancellationToken));
    }
}
