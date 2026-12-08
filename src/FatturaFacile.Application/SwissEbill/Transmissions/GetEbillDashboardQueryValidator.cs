// <copyright file="GetEbillDashboardQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SwissEbill.Transmissions;

/// <summary>
/// Validates <see cref="GetEbillDashboardQuery"/>.
/// </summary>
public sealed class GetEbillDashboardQueryValidator : AbstractValidator<GetEbillDashboardQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetEbillDashboardQueryValidator"/> class.
    /// </summary>
    public GetEbillDashboardQueryValidator()
    {
        _ = RuleFor(q => q.Filter).SetValidator(new EbillTransmissionFilterValidator()).OverridePropertyName(string.Empty);
    }
}
