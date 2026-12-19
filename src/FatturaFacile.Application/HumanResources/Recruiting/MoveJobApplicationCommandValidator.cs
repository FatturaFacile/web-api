// <copyright file="MoveJobApplicationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Validates <see cref="MoveJobApplicationCommand"/>.</summary>
public sealed class MoveJobApplicationCommandValidator : AbstractValidator<MoveJobApplicationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="MoveJobApplicationCommandValidator"/> class.</summary>
    /// <param name="stages">The stages.</param>
    public MoveJobApplicationCommandValidator(IRepository<PipelineStage> stages)
    {
        ArgumentNullException.ThrowIfNull(stages);
        this.Check<MoveJobApplicationCommand>((command, failures) => _ = ContractRules.Filled(failures, "pipeline_stage_id", command.PipelineStageId, Presence.Required));
        this.CheckLookups<MoveJobApplicationCommand>(async (command, failures, cancellationToken) =>
        {
            if (command.PipelineStageId.Or(fallback: null) is { } id && !await stages.AnyAsync(x => x.Id == id, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "pipeline_stage_id", "The selected pipeline stage id is invalid.");
            }
        });
    }
}
