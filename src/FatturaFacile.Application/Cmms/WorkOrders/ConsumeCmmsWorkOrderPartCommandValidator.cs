// <copyright file="ConsumeCmmsWorkOrderPartCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Validates <see cref="ConsumeCmmsWorkOrderPartCommand"/>.</summary>
public sealed class ConsumeCmmsWorkOrderPartCommandValidator : AbstractValidator<ConsumeCmmsWorkOrderPartCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ConsumeCmmsWorkOrderPartCommandValidator"/> class.</summary>
    public ConsumeCmmsWorkOrderPartCommandValidator()
    {
        this.Check((command, failures) =>
            AssetRules.DecimalPlaces(failures, "quantity", command.Quantity, 4, 0m, CmmsWorkOrderRules.MaxQuantity, minExclusive: true));
    }
}
