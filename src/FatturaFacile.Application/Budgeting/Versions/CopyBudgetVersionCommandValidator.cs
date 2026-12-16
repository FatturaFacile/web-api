// <copyright file="CopyBudgetVersionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Budgeting;
using FluentValidation;

namespace FatturaFacile.Application.Budgeting.Versions;

/// <summary>Validates <see cref="CopyBudgetVersionCommand"/>.</summary>
public sealed class CopyBudgetVersionCommandValidator : AbstractValidator<CopyBudgetVersionCommand>
{
    private static readonly string[] CopyTypes = [BudgetVersionTypes.Budget, BudgetVersionTypes.Forecast];

    /// <summary>Initializes a new instance of the <see cref="CopyBudgetVersionCommandValidator"/> class.</summary>
    public CopyBudgetVersionCommandValidator()
    {
        this.Check((command, failures) =>
    {
        ContractRules.Text(failures, "name", command.Name, Presence.Required, 160);
        ContractRules.Text(failures, "description", command.Description, Presence.Optional, 2000);
        ContractRules.OneOf(failures, "version_type", command.VersionType, Presence.RequiredWhenSent, CopyTypes);
    });
    }
}
