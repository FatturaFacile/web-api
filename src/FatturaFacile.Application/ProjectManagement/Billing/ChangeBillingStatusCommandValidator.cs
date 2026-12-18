// <copyright file="ChangeBillingStatusCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.ProjectManagement;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Validates <see cref="ChangeBillingStatusCommand"/>.</summary>
public sealed class ChangeBillingStatusCommandValidator : AbstractValidator<ChangeBillingStatusCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ChangeBillingStatusCommandValidator"/> class.</summary>
    public ChangeBillingStatusCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "billing_status", command.BillingStatus, Presence.Required, PrjBillingVocabulary.ContractStatuses);
            ContractRules.WholeNumber(failures, "expected_version", command.ExpectedVersion, Presence.Optional, 1);
        });
    }
}
