// <copyright file="ApproveThreeWayVarianceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Fulfilment;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.ThreeWayMatching;

/// <summary>
/// Validates <see cref="ApproveThreeWayVarianceCommand"/> (Laravel "ApproveThreeWayMatchVarianceRequest").
/// </summary>
public sealed class ApproveThreeWayVarianceCommandValidator : AbstractValidator<ApproveThreeWayVarianceCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ApproveThreeWayVarianceCommandValidator"/> class.
    /// </summary>
    public ApproveThreeWayVarianceCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
            FulfilmentValidation.RequiredText(command.Reason, "reason", ProcurementLimits.CommentsMaxLength, context));
    }
}
