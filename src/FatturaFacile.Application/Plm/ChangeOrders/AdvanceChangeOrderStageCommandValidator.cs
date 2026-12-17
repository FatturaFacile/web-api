// <copyright file="AdvanceChangeOrderStageCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Plm;
using FluentValidation;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Validates the requested stage.</summary>
public sealed class AdvanceChangeOrderStageCommandValidator : AbstractValidator<AdvanceChangeOrderStageCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AdvanceChangeOrderStageCommandValidator"/> class.</summary>
    public AdvanceChangeOrderStageCommandValidator()
    {
        this.Check((command, failures) =>
            ContractRules.OneOf(failures, "workflow_stage", command.WorkflowStage, Presence.Required, PlmVocabulary.WorkflowStages));
    }
}
