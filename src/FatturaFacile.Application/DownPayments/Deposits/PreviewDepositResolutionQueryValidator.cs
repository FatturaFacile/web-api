// <copyright file="PreviewDepositResolutionQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.DownPayments.Deposits;

/// <summary>
/// Validates <see cref="PreviewDepositResolutionQuery"/>.
/// </summary>
public sealed class PreviewDepositResolutionQueryValidator : AbstractValidator<PreviewDepositResolutionQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PreviewDepositResolutionQueryValidator"/> class.
    /// </summary>
    public PreviewDepositResolutionQueryValidator()
    {
        this.Check((query, failures) => DepositResolutionRules.Check(failures, query.Resolution, query.Date, query.RefundMode, query.PaymentAccount, query.Notes));
    }
}
