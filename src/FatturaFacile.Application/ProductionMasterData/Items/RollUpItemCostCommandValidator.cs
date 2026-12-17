// <copyright file="RollUpItemCostCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProductionMasterData.Items;

/// <summary>Validates the date.</summary>
public sealed class RollUpItemCostCommandValidator : AbstractValidator<RollUpItemCostCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RollUpItemCostCommandValidator"/> class.</summary>
    public RollUpItemCostCommandValidator()
    {
        this.Check((command, failures) => _ = QueryRules.Date(failures, "date", command.Date));
    }
}
