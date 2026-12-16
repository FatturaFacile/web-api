// <copyright file="PreviewPickingShortQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation;

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>Validates <see cref="PreviewPickingShortQuery"/>.</summary>
public sealed class PreviewPickingShortQueryValidator : AbstractValidator<PreviewPickingShortQuery>
{
    /// <summary>Initializes a new instance of the <see cref="PreviewPickingShortQueryValidator"/> class.</summary>
    public PreviewPickingShortQueryValidator()
    {
        this.Check((query, failures) =>
        {
            ContractRules.Amount(failures, "quantity", query.Quantity, Presence.Required, min: 0m, max: PickingTaskRules.MaxQuantity);
            ContractRules.OneOf(failures, "reason", query.Reason, Presence.Optional, WmsShortReasons.All);
        });
    }
}
