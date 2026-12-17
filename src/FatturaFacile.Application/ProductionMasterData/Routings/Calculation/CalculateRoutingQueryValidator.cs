// <copyright file="CalculateRoutingQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProductionMasterData.Routings.Calculation;

/// <summary>Validates the simulation.</summary>
public sealed class CalculateRoutingQueryValidator : AbstractValidator<CalculateRoutingQuery>
{
    /// <summary>Initializes a new instance of the <see cref="CalculateRoutingQueryValidator"/> class.</summary>
    public CalculateRoutingQueryValidator()
    {
        this.Check((query, failures) =>
            ContractRules.Amount(failures, "quantity", query.Quantity, Presence.Optional, 0m, MasterDataRules.MaxAmount, minExclusive: true));
    }
}
