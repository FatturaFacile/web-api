// <copyright file="CreateRebateAgreementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Rebates.Agreements;

/// <summary>
/// Validates <see cref="CreateRebateAgreementCommand"/>, worded like the Laravel "AgreementRequest".
/// </summary>
public sealed class CreateRebateAgreementCommandValidator : AbstractValidator<CreateRebateAgreementCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateRebateAgreementCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The checks that need the database.</param>
    public CreateRebateAgreementCommandValidator(RebateAgreementLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) => RebateAgreementRules.Check(failures, command, creating: true));
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckAsync(failures, command, ignoredAgreement: null, cancellationToken));
    }
}
