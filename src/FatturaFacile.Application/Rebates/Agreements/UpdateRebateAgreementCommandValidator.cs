// <copyright file="UpdateRebateAgreementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Rebates.Agreements;

/// <summary>
/// Validates <see cref="UpdateRebateAgreementCommand"/>, worded like the Laravel "AgreementRequest" of a PUT: only the fields sent are
/// checked.
/// </summary>
public sealed class UpdateRebateAgreementCommandValidator : AbstractValidator<UpdateRebateAgreementCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateRebateAgreementCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The checks that need the database.</param>
    public UpdateRebateAgreementCommandValidator(RebateAgreementLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) =>
        {
            RebateAgreementRules.Check(failures, command, creating: false);
            ClmValidation.Whole(failures, "version", command.Version, Presence.RequiredWhenSent, 1, int.MaxValue);
        });
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckAsync(failures, command, command.AgreementId, cancellationToken));
    }
}
