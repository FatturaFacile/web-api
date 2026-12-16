// <copyright file="ListAlertsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.LiquidityPlanning;
using FluentValidation;

namespace FatturaFacile.Application.LiquidityPlanning.Alerts;

/// <summary>Validates <see cref="ListAlertsQuery"/>.</summary>
public sealed class ListAlertsQueryValidator : AbstractValidator<ListAlertsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListAlertsQueryValidator"/> class.</summary>
    public ListAlertsQueryValidator()
    {
        this.Check((query, failures) => ContractRules.OneOf(failures, "status", query.Status, Presence.Optional, LiquidityAlertStatuses.All));
    }
}
