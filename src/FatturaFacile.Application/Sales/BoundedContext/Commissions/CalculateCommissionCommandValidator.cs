// <copyright file="CalculateCommissionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales.BoundedContext;
using FluentValidation;

namespace FatturaFacile.Application.Sales.BoundedContext.Commissions;

/// <summary>
/// Validates <see cref="CalculateCommissionCommand"/> with the rules of the Laravel form request.
/// </summary>
public sealed class CalculateCommissionCommandValidator : AbstractValidator<CalculateCommissionCommand>
{
    private static readonly string[] AgentJurisdictionValues = ["IT", "CH"];

    /// <summary>
    /// Initializes a new instance of the <see cref="CalculateCommissionCommandValidator"/> class.
    /// </summary>
    public CalculateCommissionCommandValidator()
    {
        this.OptionalText(c => c.StatementNumber.Value, "statement_number", 40);
        this.RequiredText(c => c.AgentName.Value, "agent_name", 160);
        this.RequiredChoice(c => c.AgentJurisdiction.Value, "agent_jurisdiction", AgentJurisdictionValues);
        this.RequiredChoice(c => c.AccrualBasis.Value, "accrual_basis", CommissionAccrualBases.Values);
        this.OptionalText(c => c.PeriodLabel.Value, "period_label", 24);
        this.OptionalExactText(c => c.Currency.Value, "currency", 3);
        this.RequiredNumber(c => c.CommissionableBase.Value, "commissionable_base", min: 0m, max: null);
        this.OptionalNumber(c => c.SplitOverridePct.Value, "split_override_pct", min: 0m, max: 100m);
    }
}
